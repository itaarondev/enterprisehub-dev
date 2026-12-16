using EnterpriseHub.Api.Features.Auth.Login;
using EnterpriseHub.IntegrationTests.Common;
using System.Net;
using System.Net.Http.Json;

namespace EnterpriseHub.IntegrationTests.Features.Auth
{
    public sealed class LoginRateLimitTests(EnterpriseHubApiFactory factory)
    {
        // Un correo inexistente: los intentos fallidos no bloquean (lockout) a los usuarios que usan otras pruebas.
        private static readonly LoginRequest UnknownUser = new("nadie@ejemplo.test", "Incorrecta-123!");

        [Fact]
        public async Task Login_SixthAttemptFromSameIp_Returns429()
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            using var client = factory.CreateHttpsClient();
            await client.RefreshAntiforgeryTokenAsync(cancellationToken);

            await ExhaustLoginLimitAsync(client, cancellationToken);
            var response = await client.PostAsJsonAsync("/api/auth/login", UnknownUser, cancellationToken);

            Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        }

        [Fact]
        public async Task Login_LimitReachedByOtherIp_DoesNotAffectThisClient()
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            using var exhaustedClient = factory.CreateHttpsClient();
            using var otherClient = factory.CreateHttpsClient();
            await exhaustedClient.RefreshAntiforgeryTokenAsync(cancellationToken);
            await otherClient.RefreshAntiforgeryTokenAsync(cancellationToken);
            await ExhaustLoginLimitAsync(exhaustedClient, cancellationToken);

            var response = await otherClient.PostAsJsonAsync("/api/auth/login", UnknownUser, cancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // Consume los 5 permisos de la ventana; cada intento debe ser un 401 normal.
        private static async Task ExhaustLoginLimitAsync(HttpClient client, CancellationToken cancellationToken)
        {
            for (var attempt = 1; attempt <= 5; attempt++)
            {
                var response = await client.PostAsJsonAsync("/api/auth/login", UnknownUser, cancellationToken);
                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            }
        }
    }
}
