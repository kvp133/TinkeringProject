using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Tinkering.Application.Services;
using Xunit;

namespace Tinkering.UnitTests.Services.Judge0
{
    public class Judge0ServiceGetAllLanguagesAccountTests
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

        [Fact(DisplayName = "UTCID01 - Judge0 error → propagated")]
        public async Task GetLanguages_UTCID01_Error()
        {
            var handler = new DelegateHttpMessageHandler((req, ct) => new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("error")
            });
            var (service, _) = CreateService(handler);

            var response = await service.GetAllLanguagesAsync(CancellationToken.None);

            response.IsSuccess.Should().BeFalse();
            response.StatusCode.Should().Be(500);
            response.Message.Should().Contain("Judge0 error");
        }

        [Fact(DisplayName = "UTCID02 - Success → returns languages")]
        public async Task GetLanguages_UTCID02_Success()
        {
            var handler = new DelegateHttpMessageHandler((req, ct) =>
            {
                req.Headers.Contains("X-Auth-Token").Should().BeTrue();
                req.Headers.Contains("X-Auth-User").Should().BeTrue();
                var json = "[{\"id\":71,\"name\":\"Python\"}]";
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json)
                };
            });
            var (service, _) = CreateService(handler);

            var response = await service.GetAllLanguagesAsync(CancellationToken.None);

            response.IsSuccess.Should().BeTrue();
            response.Data.Should().NotBeNull();
            response.Data!.Should().HaveCount(1);
            response.Data![0].Id.Should().Be(71);
        }
    }
}

