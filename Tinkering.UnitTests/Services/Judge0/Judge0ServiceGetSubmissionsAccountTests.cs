using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Tinkering.Application.Services;
using Xunit;

namespace Tinkering.UnitTests.Services.Judge0
{
    public class Judge0ServiceGetSubmissionsAccountTests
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

        [Fact(DisplayName = "UTCID01 - Empty token list → bad request")]
        public async Task GetSubmissions_UTCID01_NoTokens()
        {
            var handler = new DelegateHttpMessageHandler((req, ct) => new HttpResponseMessage(HttpStatusCode.OK));
            var (service, _) = CreateService(handler);

            var response = await service.GetSubmissionsByTokensAsync(Array.Empty<string>(), null, true, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Tokens list is empty");
        }

        [Fact(DisplayName = "UTCID02 - Judge0 error → propagated")]
        public async Task GetSubmissions_UTCID02_Judge0Error()
        {
            var handler = new DelegateHttpMessageHandler((req, ct) => new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("error")
            });
            var (service, _) = CreateService(handler);

            var response = await service.GetSubmissionsByTokensAsync(new[] { "t1" }, null, true, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(400);
            response.Message.Should().Contain("Judge0 error");
        }

        [Fact(DisplayName = "UTCID03 - Malformed JSON → invalid response")]
        public async Task GetSubmissions_UTCID03_InvalidJson()
        {
            var handler = new DelegateHttpMessageHandler((req, ct) => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"invalid\":true}")
            });
            var (service, _) = CreateService(handler);

            var response = await service.GetSubmissionsByTokensAsync(new[] { "t1" }, null, true, CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(502);
        }

        [Fact(DisplayName = "UTCID04 - Success → returns submissions")]
        public async Task GetSubmissions_UTCID04_Success()
        {
            var payload = new[]
            {
                new { token = "t1", stdout = Tinkering.Utils.CUtils.EncodeBase64("output") }
            };
            var handler = new DelegateHttpMessageHandler((req, ct) =>
            {
                var json = JsonSerializer.Serialize(payload);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json)
                };
            });
            var (service, _) = CreateService(handler);

            var response = await service.GetSubmissionsByTokensAsync(new[] { "t1" }, null, true, CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Should().HaveCount(1);
            response.Data![0].Token.Should().Be("t1");
        }
    }
}

