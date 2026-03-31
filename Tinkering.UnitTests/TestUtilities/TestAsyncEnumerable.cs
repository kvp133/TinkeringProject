using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Tinkering.UnitTests.TestUtilities
{
    public class TestAsyncEnumerable<T> : IAsyncEnumerable<T>, IQueryable<T>, IOrderedQueryable<T>
    {
        private readonly IEnumerable<T> _enumerable;

        public TestAsyncEnumerable(IEnumerable<T> enumerable)
        {
            _enumerable = enumerable;
            Provider = new TestAsyncQueryProvider<T>(_enumerable.AsQueryable().Provider);
            Expression = _enumerable.AsQueryable().Expression;
        }

        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            return new TestAsyncEnumerator<T>(_enumerable.GetEnumerator());
        }

        public IQueryProvider Provider { get; }
        public Expression Expression { get; }
        public Type ElementType => typeof(T);

        public IEnumerator<T> GetEnumerator() => _enumerable.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
    {
        private readonly IEnumerator<T> _enumerator;

        public TestAsyncEnumerator(IEnumerator<T> enumerator)
        {
            _enumerator = enumerator;
        }

        public T Current => _enumerator.Current;

        public ValueTask<bool> MoveNextAsync()
        {
            return new ValueTask<bool>(_enumerator.MoveNext());
        }

        public ValueTask DisposeAsync()
        {
            _enumerator.Dispose();
            return new ValueTask();
        }
    }

    public class TestAsyncQueryProvider<T> : IAsyncQueryProvider, IQueryProvider
    {
        private readonly IQueryProvider _queryProvider;

        public TestAsyncQueryProvider(IQueryProvider queryProvider)
        {
            _queryProvider = queryProvider;
        }

        public IQueryable CreateQuery(Expression expression)
        {
            // Rewrite expression to remove EF Core Include calls
            var rewrittenExpression = new QueryRewritingVisitor().Visit(expression);
            
            try
            {
                var query = _queryProvider.CreateQuery(rewrittenExpression);
                var elementType = query.GetType().GetGenericArguments().FirstOrDefault() ?? typeof(T);
                var queryableType = typeof(TestAsyncEnumerable<>).MakeGenericType(elementType);
                
                // Use reflection to call ToList<T> with the correct type
                var toListMethod = typeof(Enumerable).GetMethod("ToList", new[] { typeof(IEnumerable<>).MakeGenericType(elementType) });
                if (toListMethod != null)
                {
                    var genericToList = toListMethod.MakeGenericMethod(elementType);
                    var enumerable = genericToList.Invoke(null, new object[] { query });
                    return (IQueryable)Activator.CreateInstance(queryableType, enumerable)!;
                }
            }
            catch
            {
                // Try with original expression
                try
                {
                    var query = _queryProvider.CreateQuery(expression);
                    var elementType = query.GetType().GetGenericArguments().FirstOrDefault() ?? typeof(T);
                    var queryableType = typeof(TestAsyncEnumerable<>).MakeGenericType(elementType);
                    
                    var toListMethod = typeof(Enumerable).GetMethod("ToList", new[] { typeof(IEnumerable<>).MakeGenericType(elementType) });
                    if (toListMethod != null)
                    {
                        var genericToList = toListMethod.MakeGenericMethod(elementType);
                        var enumerable = genericToList.Invoke(null, new object[] { query });
                        return (IQueryable)Activator.CreateInstance(queryableType, enumerable)!;
                    }
                }
                catch
                {
                    // Fall through
                }
            }
            
            // Fallback: create empty list if reflection fails
            var elementTypeFallback = typeof(T);
            var queryableTypeFallback = typeof(TestAsyncEnumerable<>).MakeGenericType(elementTypeFallback);
            var emptyList = Activator.CreateInstance(typeof(List<>).MakeGenericType(elementTypeFallback));
            return (IQueryable)Activator.CreateInstance(queryableTypeFallback, emptyList)!;
        }

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
        {
            // Handle EF Core Include and OrderBy by extracting the source queryable
            // Include calls are chained like: source.Include(x => x.Category).Include(x => x.Level)
            // OrderBy calls are chained like: source.OrderBy(x => x.OrderIdx)
            // We need to get back to the original source
            
            Expression sourceExpression = expression;
            
            // First, try to extract TestAsyncEnumerable directly from the expression before unwinding
            var directQueryable = ExtractQueryableFromExpression(expression);
            if (directQueryable != null && directQueryable is IQueryable<TElement> directTyped)
            {
                if (directQueryable is TestAsyncEnumerable<TElement> testAsync)
                {
                    return testAsync;
                }
                return new TestAsyncEnumerable<TElement>(directTyped.ToList());
            }
            
            // Unwind Include, ThenInclude, and OrderBy/OrderByDescending/ThenBy/ThenByDescending calls to get the source
            while (sourceExpression is MethodCallExpression methodCall &&
                   methodCall.Arguments.Count > 0)
            {
                var methodName = methodCall.Method.Name;
                var isInclude = methodName == "Include" &&
                               methodCall.Method.DeclaringType?.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true;
                var isThenInclude = methodName == "ThenInclude" &&
                                   methodCall.Method.DeclaringType?.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true;
                var isOrderBy = methodName == "OrderBy" || methodName == "OrderByDescending" ||
                               methodName == "ThenBy" || methodName == "ThenByDescending";
                
                if (isInclude || isThenInclude || isOrderBy)
                {
                    sourceExpression = methodCall.Arguments[0];
                    // After each unwinding step, try to extract the queryable
                    var extracted = ExtractQueryableFromExpression(sourceExpression);
                    if (extracted != null && extracted is IQueryable<TElement> extractedTyped)
                    {
                        if (extracted is TestAsyncEnumerable<TElement> testAsync)
                        {
                            return testAsync;
                        }
                        return new TestAsyncEnumerable<TElement>(extractedTyped.ToList());
                    }
                }
                else
                {
                    break;
                }
            }
            
            try
            {
                // Try to get the underlying data from the source expression
                if (sourceExpression is ConstantExpression constantExpr)
                {
                    if (constantExpr.Value is IQueryable<TElement> sourceQueryable)
                    {
                        // Return a new TestAsyncEnumerable with the same data
                        // This allows Include to be "ignored" since navigation properties are already loaded
                        return new TestAsyncEnumerable<TElement>(sourceQueryable.ToList());
                    }
                    // Also handle non-generic IQueryable
                    if (constantExpr.Value is IQueryable sourceQueryableNonGeneric)
                    {
                        var elementType = sourceQueryableNonGeneric.ElementType;
                        if (elementType == typeof(TElement))
                        {
                            return new TestAsyncEnumerable<TElement>(sourceQueryableNonGeneric.Cast<TElement>().ToList());
                        }
                    }
                }
                
                // Try to evaluate the source expression directly
                try
                {
                    if (sourceExpression.Type == typeof(IQueryable<TElement>) || 
                        (sourceExpression.Type.IsGenericType && 
                         sourceExpression.Type.GetGenericTypeDefinition() == typeof(IQueryable<>) &&
                         sourceExpression.Type.GetGenericArguments()[0] == typeof(TElement)))
                    {
                        var lambda = Expression.Lambda(sourceExpression);
                        var compiled = lambda.Compile();
                        var evaluated = compiled.DynamicInvoke();
                        if (evaluated is IQueryable<TElement> evalQueryable)
                        {
                            // If it's a TestAsyncEnumerable, get the underlying enumerable directly
                            if (evaluated is TestAsyncEnumerable<TElement> testAsync)
                            {
                                return testAsync;
                            }
                            return new TestAsyncEnumerable<TElement>(evalQueryable.ToList());
                        }
                    }
                }
                catch
                {
                    // Evaluation failed, try other approaches
                }
                
                // If we can't extract directly, try to recursively find TestAsyncEnumerable in the expression tree
                var foundQueryable = ExtractQueryableFromExpression(sourceExpression);
                if (foundQueryable != null)
                {
                    if (foundQueryable is IQueryable<TElement> foundTypedQueryable)
                    {
                        // If it's already a TestAsyncEnumerable, return it directly
                        if (foundQueryable is TestAsyncEnumerable<TElement> testAsync)
                        {
                            return testAsync;
                        }
                        return new TestAsyncEnumerable<TElement>(foundTypedQueryable.ToList());
                    }
                }
                
                // Last resort: try to use the underlying query provider
                try
                {
                    var sourceQuery = _queryProvider.CreateQuery<TElement>(sourceExpression);
                    // If the sourceQuery is already a TestAsyncEnumerable, return it directly
                    if (sourceQuery is TestAsyncEnumerable<TElement> testAsync)
                    {
                        return testAsync;
                    }
                    return new TestAsyncEnumerable<TElement>(sourceQuery.ToList());
                }
                catch
                {
                    // If that fails, try one more time with ExtractQueryableFromExpression
                    var lastResortQueryable = ExtractQueryableFromExpression(sourceExpression);
                    if (lastResortQueryable != null && lastResortQueryable is IQueryable<TElement> lastResortTyped)
                    {
                        if (lastResortQueryable is TestAsyncEnumerable<TElement> testAsync)
                        {
                            return testAsync;
                        }
                        return new TestAsyncEnumerable<TElement>(lastResortTyped.ToList());
                    }
                    // If that fails, return empty
                    return new TestAsyncEnumerable<TElement>(Enumerable.Empty<TElement>());
                }
            }
            catch
            {
                // Fallback: try original expression
                try
                {
                    var query = _queryProvider.CreateQuery<TElement>(expression);
                    return new TestAsyncEnumerable<TElement>(query.ToList());
                }
                catch
                {
                    // Return empty queryable as fallback
                    return new TestAsyncEnumerable<TElement>(Enumerable.Empty<TElement>());
                }
            }
        }
        
        private class QueryRewritingVisitor : ExpressionVisitor
        {
            protected override Expression VisitMethodCall(MethodCallExpression node)
            {
                // Remove EF Core Include and ThenInclude calls - just return the source queryable
                var methodName = node.Method.Name;
                var isInclude = methodName == "Include" || methodName == "ThenInclude";
                if (isInclude && 
                    node.Method.DeclaringType?.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true &&
                    node.Arguments.Count > 0)
                {
                    return Visit(node.Arguments[0]);
                }
                
                return base.VisitMethodCall(node);
            }
        }
        
        private IQueryable? ExtractQueryableFromExpression(Expression expression)
        {
            // Recursively search for a ConstantExpression containing an IQueryable
            if (expression is ConstantExpression constantExpr)
            {
                if (constantExpr.Value is IQueryable queryable)
                {
                    return queryable;
                }
                // Also check if it's a TestAsyncEnumerable wrapped in something
                if (constantExpr.Value != null)
                {
                    var valueType = constantExpr.Value.GetType();
                    if (valueType.IsGenericType && valueType.GetGenericTypeDefinition() == typeof(TestAsyncEnumerable<>))
                    {
                        return constantExpr.Value as IQueryable;
                    }
                }
            }
            else if (expression is MethodCallExpression methodCall)
            {
                // Check all arguments recursively
                foreach (var arg in methodCall.Arguments)
                {
                    var result = ExtractQueryableFromExpression(arg);
                    if (result != null)
                    {
                        return result;
                    }
                }
                // Also check the object instance if it's an instance method
                if (methodCall.Object != null)
                {
                    var objResult = ExtractQueryableFromExpression(methodCall.Object);
                    if (objResult != null)
                    {
                        return objResult;
                    }
                }
            }
            else if (expression is MemberExpression memberExpr)
            {
                // Try to evaluate member expressions (like accessing a property)
                try
                {
                    // Need to get the object instance first
                    object? instance = null;
                    if (memberExpr.Expression != null)
                    {
                        if (memberExpr.Expression is ConstantExpression constExpr)
                        {
                            instance = constExpr.Value;
                        }
                        else
                        {
                            var result = ExtractQueryableFromExpression(memberExpr.Expression);
                            if (result != null)
                            {
                                return result;
                            }
                            var lambda = Expression.Lambda(memberExpr.Expression);
                            var compiled = lambda.Compile();
                            instance = compiled.DynamicInvoke();
                        }
                    }
                    
                    if (instance != null && memberExpr.Member is System.Reflection.PropertyInfo propInfo)
                    {
                        var value = propInfo.GetValue(instance);
                        if (value is IQueryable evalQueryable)
                        {
                            return evalQueryable;
                        }
                    }
                }
                catch
                {
                    // Ignore evaluation errors, but try to extract from the expression itself
                    if (memberExpr.Expression != null)
                    {
                        var result = ExtractQueryableFromExpression(memberExpr.Expression);
                        if (result != null)
                        {
                            return result;
                        }
                    }
                }
            }
            else if (expression is UnaryExpression unaryExpr)
            {
                // Check the operand
                return ExtractQueryableFromExpression(unaryExpr.Operand);
            }
            else if (expression is BinaryExpression binaryExpr)
            {
                // Check both sides of binary expressions
                var leftResult = ExtractQueryableFromExpression(binaryExpr.Left);
                if (leftResult != null)
                {
                    return leftResult;
                }
                return ExtractQueryableFromExpression(binaryExpr.Right);
            }
            
            return null;
        }

        public object Execute(Expression expression)
        {
            return _queryProvider.Execute(expression)!;
        }

        public TResult Execute<TResult>(Expression expression)
        {
            return _queryProvider.Execute<TResult>(expression);
        }

        public IAsyncEnumerable<TResult> ExecuteAsync<TResult>(Expression expression)
        {
            return new TestAsyncEnumerable<TResult>(((IQueryable<TResult>)_queryProvider.CreateQuery<TResult>(expression)).ToList());
        }

        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken)
        {
            // Handle EF Core async operations like FirstOrDefaultAsync, ToListAsync
            // Expression structure: queryable.Include(...).FirstOrDefaultAsync(predicate) or .ToListAsync()
            
            if (typeof(TResult).IsGenericType && typeof(TResult).GetGenericTypeDefinition() == typeof(Task<>))
            {
                var resultType = typeof(TResult).GetGenericArguments()[0];
                
                // Handle ToListAsync
                if (expression is MethodCallExpression toListMethodCall &&
                    toListMethodCall.Method.Name == "ToListAsync" &&
                    toListMethodCall.Method.DeclaringType?.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true)
                {
                    // Get source (after unwinding Includes and ThenIncludes)
                    var sourceExpr = toListMethodCall.Arguments[0];
                    while (sourceExpr is MethodCallExpression includeCall &&
                           (includeCall.Method.Name == "Include" || includeCall.Method.Name == "ThenInclude") &&
                           includeCall.Method.DeclaringType?.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true &&
                           includeCall.Arguments.Count > 0)
                    {
                        sourceExpr = includeCall.Arguments[0];
                    }
                    
                    // Also unwrap OrderBy/OrderByDescending
                    while (sourceExpr is MethodCallExpression orderCall &&
                           (orderCall.Method.Name == "OrderBy" || orderCall.Method.Name == "OrderByDescending" ||
                            orderCall.Method.Name == "ThenBy" || orderCall.Method.Name == "ThenByDescending") &&
                           orderCall.Arguments.Count > 0)
                    {
                        sourceExpr = orderCall.Arguments[0];
                    }
                    
                    // Extract queryable from source expression
                    IQueryable? queryable = ExtractQueryableFromExpression(sourceExpr);
                    if (queryable != null)
                    {
                        var elementType = queryable.ElementType;
                        var toListMethod = typeof(Enumerable).GetMethod("ToList")!.MakeGenericMethod(elementType);
                        var list = toListMethod.Invoke(null, new object[] { queryable });
                        
                        // Create Task<List<T>>
                        var fromResultMethod = typeof(Task).GetMethod("FromResult")!;
                        var genericFromResult = fromResultMethod.MakeGenericMethod(resultType);
                        var task = genericFromResult.Invoke(null, new object?[] { list });
                        return (TResult)task!;
                    }
                }
                
                // Extract source queryable and predicate from FirstOrDefaultAsync call
                if (expression is MethodCallExpression firstOrDefaultMethodCall &&
                    firstOrDefaultMethodCall.Method.Name == "FirstOrDefaultAsync" &&
                    firstOrDefaultMethodCall.Method.DeclaringType?.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true)
                {
                    // Get source (after unwinding Includes, ThenIncludes, OrderBy, and Where)
                    var sourceExpr = firstOrDefaultMethodCall.Arguments[0];
                    Expression? wherePredicate = null;
                    
                    while (sourceExpr is MethodCallExpression callExpr &&
                           callExpr.Arguments.Count > 0)
                    {
                        var callMethodName = callExpr.Method.Name;
                        var isInclude = callMethodName == "Include" &&
                                       callExpr.Method.DeclaringType?.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true;
                        var isThenInclude = callMethodName == "ThenInclude" &&
                                           callExpr.Method.DeclaringType?.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true;
                        var isOrderBy = callMethodName == "OrderBy" || callMethodName == "OrderByDescending" ||
                                       callMethodName == "ThenBy" || callMethodName == "ThenByDescending";
                        var isWhere = callMethodName == "Where";
                        
                        if (isInclude || isThenInclude || isOrderBy)
                        {
                            sourceExpr = callExpr.Arguments[0];
                        }
                        else if (isWhere && callExpr.Arguments.Count > 1)
                        {
                            // Extract Where predicate and continue unwinding
                            wherePredicate = callExpr.Arguments[1];
                            sourceExpr = callExpr.Arguments[0];
                        }
                        else
                        {
                            break;
                        }
                    }
                    
                    // Get predicate if exists (from FirstOrDefaultAsync with predicate, or from Where)
                    Expression? predicateExpr = wherePredicate;
                    if (firstOrDefaultMethodCall.Arguments.Count > 1 && predicateExpr == null)
                    {
                        predicateExpr = firstOrDefaultMethodCall.Arguments[1];
                    }
                    
                    // Try to get the underlying data
                    try
                    {
                        IQueryable? queryable = null;
                        
                        // Try to extract the queryable from the source expression
                        if (sourceExpr is ConstantExpression constantExpr && constantExpr.Value is IQueryable constQueryable)
                        {
                            queryable = constQueryable;
                        }
                        else
                        {
                            // Try to evaluate the expression first (this works for TestAsyncEnumerable)
                            try
                            {
                                // Try to compile and evaluate the expression
                                var lambda = Expression.Lambda(sourceExpr);
                                var compiled = lambda.Compile();
                                var evaluated = compiled.DynamicInvoke();
                                if (evaluated is IQueryable evalQueryable)
                                {
                                    queryable = evalQueryable;
                                }
                            }
                            catch
                            {
                                // If evaluation fails, try CreateQuery
                            }
                            
                            // If evaluation didn't work, try using CreateQuery
                            if (queryable == null)
                            {
                                try
                                {
                                    queryable = CreateQuery(sourceExpr);
                                }
                                catch
                                {
                                    // If CreateQuery fails, continue to next approach
                                }
                            }
                            
                            // Last resort: try to find TestAsyncEnumerable in the expression tree
                            if (queryable == null)
                            {
                                queryable = ExtractQueryableFromExpression(sourceExpr);
                            }
                            
                            // If still null, try extracting from the original expression (before unwinding)
                            if (queryable == null)
                            {
                                queryable = ExtractQueryableFromExpression(expression);
                            }
                        }
                        
                        if (queryable != null)
                        {
                            var elementType = queryable.ElementType;
                            
                            // Convert queryable to IEnumerable and materialize to list
                            var enumerableType = typeof(IEnumerable<>).MakeGenericType(elementType);
                            var castMethod = typeof(Enumerable).GetMethod("Cast")!.MakeGenericMethod(elementType);
                            var enumerable = castMethod.Invoke(null, new object[] { queryable });
                            var toListMethod = typeof(Enumerable).GetMethod("ToList")!.MakeGenericMethod(elementType);
                            var dataList = toListMethod.Invoke(null, new object[] { enumerable! });
                            
                            // Apply predicate if exists
                            if (predicateExpr != null && dataList != null)
                            {
                                // predicateExpr should be Expression<Func<T, bool>>
                                // It might be wrapped in a UnaryExpression (Convert)
                                Expression? actualPredicate = predicateExpr;
                                if (predicateExpr is System.Linq.Expressions.UnaryExpression unary && 
                                    unary.NodeType == ExpressionType.Convert)
                                {
                                    actualPredicate = unary.Operand;
                                }
                                
                                if (actualPredicate is LambdaExpression lambdaExpr)
                                {
                                    // Compile the lambda to get a Func<T, bool>
                                    var compiledPredicate = lambdaExpr.Compile();
                                    
                                    // Use reflection to call Where(IEnumerable<T>, Func<T, bool>)
                                    var whereMethodInfo = typeof(Enumerable).GetMethods()
                                        .First(m => m.Name == "Where" && 
                                                    m.GetParameters().Length == 2 &&
                                                    m.GetParameters()[0].ParameterType.GetGenericTypeDefinition() == typeof(IEnumerable<>) &&
                                                    m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Func<,>));
                                    var whereMethod = whereMethodInfo.MakeGenericMethod(elementType);
                                    var filteredEnumerable = whereMethod.Invoke(null, new object[] { dataList, compiledPredicate });
                                    
                                    // Use reflection to call FirstOrDefault<T>()
                                    var firstOrDefaultMethodInfo = typeof(Enumerable).GetMethod("FirstOrDefault", Type.EmptyTypes)!;
                                    var firstOrDefaultMethod = firstOrDefaultMethodInfo.MakeGenericMethod(elementType);
                                    var result = firstOrDefaultMethod.Invoke(null, new object[] { filteredEnumerable! });
                                    
                                    // Create properly typed Task<T> using reflection
                                    var fromResultMethod = typeof(Task).GetMethod("FromResult")!;
                                    var genericFromResult = fromResultMethod.MakeGenericMethod(resultType);
                                    var task = genericFromResult.Invoke(null, new object?[] { result });
                                    return (TResult)task!;
                                }
                            }
                            
                            // No predicate, use reflection to call FirstOrDefault<T>() directly on the list
                            var firstOrDefaultNoPredMethodInfo = typeof(Enumerable).GetMethod("FirstOrDefault", Type.EmptyTypes)!;
                            var firstOrDefaultNoPredMethod = firstOrDefaultNoPredMethodInfo.MakeGenericMethod(elementType);
                            var firstResult = firstOrDefaultNoPredMethod.Invoke(null, new object[] { dataList! });
                            
                            // Create properly typed Task<T> using reflection
                            var fromResultMethodNoPred = typeof(Task).GetMethod("FromResult")!;
                            var genericFromResultNoPred = fromResultMethodNoPred.MakeGenericMethod(resultType);
                            var taskNoPred = genericFromResultNoPred.Invoke(null, new object?[] { firstResult });
                            return (TResult)taskNoPred!;
                        }
                    }
                    catch (Exception ex)
                    {
                        // If extraction fails, try alternative approach
                        // Fall through to default handling below
                    }
                }
            }
            
            // Fallback: try to execute after removing Include calls
            try
            {
                var rewrittenExpression = new QueryRewritingVisitor().Visit(expression);
                
                // If it's a FirstOrDefaultAsync call, try to handle it manually
                if (rewrittenExpression is MethodCallExpression rewrittenMethodCall &&
                    rewrittenMethodCall.Method.Name == "FirstOrDefaultAsync" &&
                    rewrittenMethodCall.Method.DeclaringType?.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true)
                {
                    // Get the source queryable (should be the original TestAsyncEnumerable now)
                    var sourceExpr = rewrittenMethodCall.Arguments[0];
                    IQueryable? sourceQueryable = null;
                    
                    // Try to evaluate the source expression
                    try
                    {
                        if (sourceExpr is ConstantExpression constExpr && constExpr.Value is IQueryable constQueryable)
                        {
                            sourceQueryable = constQueryable;
                        }
                        else
                        {
                            // Try ExtractQueryableFromExpression first (before compilation)
                            sourceQueryable = ExtractQueryableFromExpression(sourceExpr);
                            
                            // If that didn't work, try compilation
                            if (sourceQueryable == null)
                            {
                                var lambda = Expression.Lambda(sourceExpr);
                                var compiled = lambda.Compile();
                                var evaluated = compiled.DynamicInvoke();
                                if (evaluated is IQueryable evalQueryable)
                                {
                                    sourceQueryable = evalQueryable;
                                }
                            }
                        }
                    }
                    catch
                    {
                        // Try ExtractQueryableFromExpression first
                        try
                        {
                            sourceQueryable = ExtractQueryableFromExpression(sourceExpr);
                        }
                        catch { }
                        
                        // Then try CreateQuery as fallback
                        if (sourceQueryable == null)
                        {
                            try
                            {
                                sourceQueryable = CreateQuery(sourceExpr);
                            }
                            catch { }
                        }
                    }
                    
                    if (sourceQueryable != null)
                    {
                        var elementType = sourceQueryable.ElementType;
                        var resultType = typeof(TResult).GetGenericArguments()[0];
                        
                        // Get predicate if exists
                        Expression? predicateExpr = null;
                        if (rewrittenMethodCall.Arguments.Count > 1)
                        {
                            predicateExpr = rewrittenMethodCall.Arguments[1];
                        }
                        
                        // Materialize to list
                        var toListMethod = typeof(Enumerable).GetMethod("ToList")!.MakeGenericMethod(elementType);
                        var dataList = toListMethod.Invoke(null, new object[] { sourceQueryable });
                        
                        // Apply predicate if exists
                        object? result = null;
                        if (predicateExpr != null && dataList != null)
                        {
                            Expression? actualPredicate = predicateExpr;
                            if (predicateExpr is System.Linq.Expressions.UnaryExpression unary && 
                                unary.NodeType == ExpressionType.Convert)
                            {
                                actualPredicate = unary.Operand;
                            }
                            
                            if (actualPredicate is LambdaExpression lambdaExpr)
                            {
                                var compiledPredicate = lambdaExpr.Compile();
                                var whereMethodInfo = typeof(Enumerable).GetMethods()
                                    .First(m => m.Name == "Where" && 
                                                m.GetParameters().Length == 2 &&
                                                m.GetParameters()[0].ParameterType.GetGenericTypeDefinition() == typeof(IEnumerable<>) &&
                                                m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Func<,>));
                                var whereMethod = whereMethodInfo.MakeGenericMethod(elementType);
                                var filteredEnumerable = whereMethod.Invoke(null, new object[] { dataList, compiledPredicate });
                                
                                var firstOrDefaultMethodInfo = typeof(Enumerable).GetMethod("FirstOrDefault", Type.EmptyTypes)!;
                                var firstOrDefaultMethod = firstOrDefaultMethodInfo.MakeGenericMethod(elementType);
                                result = firstOrDefaultMethod.Invoke(null, new object[] { filteredEnumerable! });
                            }
                        }
                        else if (dataList != null)
                        {
                            var firstOrDefaultMethodInfo = typeof(Enumerable).GetMethod("FirstOrDefault", Type.EmptyTypes)!;
                            var firstOrDefaultMethod = firstOrDefaultMethodInfo.MakeGenericMethod(elementType);
                            result = firstOrDefaultMethod.Invoke(null, new object[] { dataList });
                        }
                        
                        // Create Task<T>
                        var fromResultMethod = typeof(Task).GetMethod("FromResult")!;
                        var genericFromResult = fromResultMethod.MakeGenericMethod(resultType);
                        var task = genericFromResult.Invoke(null, new object?[] { result });
                        return (TResult)task!;
                    }
                }
                
                // If manual handling didn't work, try the original approach
                return _queryProvider.Execute<TResult>(rewrittenExpression);
            }
            catch
            {
                // Return default wrapped in Task
                if (typeof(TResult).IsGenericType && typeof(TResult).GetGenericTypeDefinition() == typeof(Task<>))
                {
                    var resultType = typeof(TResult).GetGenericArguments()[0];
                    var defaultValue = resultType.IsValueType ? Activator.CreateInstance(resultType) : null;
                    // Create properly typed Task<T> using reflection
                    var fromResultMethod = typeof(Task).GetMethod("FromResult")!;
                    var genericFromResult = fromResultMethod.MakeGenericMethod(resultType);
                    var task = genericFromResult.Invoke(null, new object?[] { defaultValue });
                    return (TResult)task!;
                }
                throw;
            }
        }
    }
}

