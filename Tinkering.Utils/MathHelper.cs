using System;

namespace Tinkering.Utils
{
    public static class MathHelper
    {
        public static double CalculatePercentageChange(double current, double previous)
        {
            if (Math.Abs(previous) < double.Epsilon)
            {
                return current == 0 ? 0 : 100;
            }

            var delta = (current - previous) / previous * 100;
            return Math.Round(delta, 2);
        }
    }
}

