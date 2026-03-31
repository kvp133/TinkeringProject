using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;

namespace Tinkering.UnitTests
{
    public class Judge0ServiceTests
    {
        private static (IJudge0Service service, Mock<IHttpClientFactory> factory) CreateService(HttpMessageHandler handler, IDictionary<string, string?> configValues)
        {
            var httpClient = new HttpClient(handler);
            var factoryMock = new Mock<IHttpClientFactory>();
            factoryMock.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(httpClient);

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(configValues)
                .Build();

            var service = new Judge0Service(factoryMock.Object, configuration);
            return (service, factoryMock);
        }

        private class DelegateHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _handler;

            public DelegateHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
            {
                _handler = handler;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return _handler(request, cancellationToken);
            }
        }

        [Fact]
        public async Task SubmitBatchAsync_Success_ReturnsTokens_AndSendsHeaders()
        {
            var responsePayload = new { submissions = new[] { new { token = "abc123" } } };
            var handler = new DelegateHttpMessageHandler(async (req, ct) =>
            {
                req.Headers.Contains("X-Auth-Token").Should().BeTrue();
                req.Headers.Contains("X-Auth-User").Should().BeTrue();
                var body = await req.Content!.ReadAsStringAsync(ct);
                var document = JsonDocument.Parse(body);
                document.RootElement.TryGetProperty("submissions", out var submissionsElement).Should().BeTrue();
                submissionsElement.GetArrayLength().Should().Be(1);
                var submission = submissionsElement[0];
                submission.TryGetProperty("language_id", out var languageElement).Should().BeTrue();
                languageElement.GetInt32().Should().Be(71);
                submission.TryGetProperty("source_code", out var sourceCodeElement).Should().BeTrue();
                sourceCodeElement.GetString().Should().NotBeNullOrWhiteSpace();

                var json = JsonSerializer.Serialize(responsePayload);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
            });

            var (service, _) = CreateService(handler, new Dictionary<string, string?>
            {
                ["Judge0:BaseUrl"] = "https://judge0.tinkering.vn",
                ["Judge0:AuthToken"] = "oIWZHYDooMcSauGwJVr5pRmCTr34GJdBbBg0SFi4pXj0bXMauC1wiplZJgMT2mIu",
                ["Judge0:AuthUser"] = "Fppq3iEr7pdfJR2moEZffYG7GH9xrTaTDd4M1pty8UxWK430gjzK1tkYilkppv0U"
            });
            string sourceCode = @"
                a = int(input())
                b = int(input())
                print(a + b)
            ";
            string encodedSourceCode = Tinkering.Utils.CUtils.EncodeBase64(sourceCode);
            string expectedOutput = "277";
            string stdin = @"204
            73";
            var req = new Judge0BatchRequest
            {
                Submissions = new List<Judge0SubmissionItem>
                {
                    new Judge0SubmissionItem 
                    { 
                        LanguageId = 71, 
                        SourceCode = encodedSourceCode,
                        Stdin = Tinkering.Utils.CUtils.EncodeBase64(stdin),
                        ExpectedOutput = Tinkering.Utils.CUtils.EncodeBase64(expectedOutput) 
                    }
                }
            };

            var result = await service.SubmitBatchAsync(req, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.Submissions.Should().HaveCount(1);
            result.Data!.Submissions[0].Token.Should().Be("abc123");
        }

        [Fact]
        public async Task SubmitBatchAsync_Error_PropagatesStatusAndMessage()
        {
            var handler = new DelegateHttpMessageHandler((req, ct) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("bad request", Encoding.UTF8, "text/plain")
            }));

            var (service, _) = CreateService(handler, new Dictionary<string, string?>
            {
                ["Judge0:BaseUrl"] = "https://judge0.tinkering.vn"
            });

            var req = new Judge0BatchRequest
            {
                Submissions = new List<Judge0SubmissionItem>
                {
                    new Judge0SubmissionItem
                    {
                        LanguageId = 71,
                        SourceCode = Tinkering.Utils.CUtils.EncodeBase64("print('hello')")
                    }
                }
            };
            var result = await service.SubmitBatchAsync(req, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Judge0 error");
        }

        [Fact]
        public async Task SubmitBatchAsync_ReturnsBadRequest_WhenNoValidSubmissions()
        {
            var handler = new DelegateHttpMessageHandler((req, ct) => Task.FromException<HttpResponseMessage>(new InvalidOperationException("Should not send HTTP request when submissions are invalid")));

            var (service, _) = CreateService(handler, new Dictionary<string, string?>
            {
                ["Judge0:BaseUrl"] = "https://judge0.tinkering.vn"
            });

            var req = new Judge0BatchRequest
            {
                Submissions = new List<Judge0SubmissionItem>
                {
                    new Judge0SubmissionItem { LanguageId = 0, SourceCode = null! },
                    new Judge0SubmissionItem { LanguageId = -1, SourceCode = string.Empty }
                }
            };

            var result = await service.SubmitBatchAsync(req, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("ít nhất một submission hợp lệ");
        }

        [Fact]
        public async Task GetAllLanguagesAsync_Success_ReturnsList_AndSendsHeaders()
        {
            var responsePayload = new[] { new { id = 71, name = "Python (3.8.1)" } };
            var handler = new DelegateHttpMessageHandler((req, ct) =>
            {
                req.Headers.Contains("X-Auth-Token").Should().BeTrue();
                req.Headers.Contains("X-Auth-User").Should().BeTrue();
                var json = JsonSerializer.Serialize(responsePayload);
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                });
            });

            var (service, _) = CreateService(handler, new Dictionary<string, string?>
            {
                ["Judge0:BaseUrl"] = "https://judge0.tinkering.vn",
                ["Judge0:AuthToken"] = "oIWZHYDooMcSauGwJVr5pRmCTr34GJdBbBg0SFi4pXj0bXMauC1wiplZJgMT2mIu",
                ["Judge0:AuthUser"] = "Fppq3iEr7pdfJR2moEZffYG7GH9xrTaTDd4M1pty8UxWK430gjzK1tkYilkppv0U"
            });

            var result = await service.GetAllLanguagesAsync(CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.Should().HaveCount(1);
            result.Data![0].Id.Should().Be(71);
            result.Data![0].Name.Should().Contain("Python");
        }

        [Fact]
        public async Task GetAllLanguagesAsync_Error_PropagatesStatusAndMessage()
        {
            var handler = new DelegateHttpMessageHandler((req, ct) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("server error", Encoding.UTF8, "text/plain")
            }));

            var (service, _) = CreateService(handler, new Dictionary<string, string?>
            {
                ["Judge0:BaseUrl"] = "https://judge0.tinkering.vn"
            });

            var result = await service.GetAllLanguagesAsync(CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Judge0 error");
        }
    }
}


