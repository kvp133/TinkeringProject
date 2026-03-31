using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Xunit;

namespace Tinkering.UnitTests.Services.Judge0
{
    public class Judge0ServiceSubmitBatchAccountTests
    {
        private static (Judge0Service service, Mock<IHttpClientFactory> factory) CreateService(HttpMessageHandler handler)
        {
            var client = new HttpClient(handler);
            var factory = new Mock<IHttpClientFactory>();
            factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(client);
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Judge0:BaseUrl"] = "https://judge0.example",
                    ["Judge0:AuthToken"] = "token",
                    ["Judge0:AuthUser"] = "user"
                })
                .Build();
            return (new Judge0Service(factory.Object, config), factory);
        }

        private class DelegateHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, HttpResponseMessage> _handler;

            public DelegateHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, HttpResponseMessage> handler)
            {
                _handler = handler;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return Task.FromResult(_handler(request, cancellationToken));
            }
        }

        [Fact(DisplayName = "UTCID01 - Empty submissions → 400")]
        public async Task SubmitBatch_UTCID01_NoValidSubmissions()
        {
            var handler = new DelegateHttpMessageHandler((req, ct) => new HttpResponseMessage(HttpStatusCode.OK));
            var (service, _) = CreateService(handler);

            var request = new Judge0BatchRequest { Submissions = new List<Judge0SubmissionItem>() };
            var response = await service.SubmitBatchAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("ít nhất một submission hợp lệ");
        }

        [Fact(DisplayName = "UTCID02 - Judge0 returns error status → propagate")]
        public async Task SubmitBatch_UTCID02_Judge0Error()
        {
            var handler = new DelegateHttpMessageHandler((req, ct) => new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("bad request")
            });
            var (service, _) = CreateService(handler);

            var request = BuildValidRequest();
            var response = await service.SubmitBatchAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Judge0 error");
        }

        [Fact(DisplayName = "UTCID03 - Bad JSON → 502 error")]
        public async Task SubmitBatch_UTCID03_InvalidResponse()
        {
            var handler = new DelegateHttpMessageHandler((req, ct) => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("not-json")
            });
            var (service, _) = CreateService(handler);

            var request = BuildValidRequest();
            var response = await service.SubmitBatchAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(502);
            response.Message.Should().Contain("Failed to deserialize");
        }

        [Fact(DisplayName = "UTCID04 - Happy path → returns submissions")]
        public async Task SubmitBatch_UTCID04_Success()
        {
            var payload = new
            {
                submissions = new[]
                {
                    new { token = "t1" }
                }
            };
            var handler = new DelegateHttpMessageHandler((req, ct) =>
            {
                req.Headers.Contains("X-Auth-Token").Should().BeTrue();
                req.Headers.Contains("X-Auth-User").Should().BeTrue();
                var json = JsonSerializer.Serialize(payload);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json)
                };
            });
            var (service, _) = CreateService(handler);

            var request = BuildValidRequest();
            var response = await service.SubmitBatchAsync(request, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Submissions.Should().HaveCount(1);
            response.Data.Submissions[0].Token.Should().Be("t1");
        }

        private static Judge0BatchRequest BuildValidRequest()
        {
            return new Judge0BatchRequest
            {
                Submissions = new List<Judge0SubmissionItem>
                {
                    new Judge0SubmissionItem
                    {
                        LanguageId = 71,
                        SourceCode = Tinkering.Utils.CUtils.EncodeBase64("print(1)")
                    }
                }
            };
        }
    }
}

