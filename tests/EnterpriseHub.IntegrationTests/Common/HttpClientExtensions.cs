using EnterpriseHub.Api.Features.Auth.GetAntiforgeryToken;
using System.Net.Http.Json;
using EnterpriseHub.Api.Features.Auth.Login;
using System.Net;

namespace EnterpriseHub.IntegrationTests.Common
{
    internal static class HttpClientExtensions
    {
        public const string AntiforgeryHeaderName = "X-XSRF-TOKEN";

        // Igual que el script de Bruno: pide un token y lo deja en el header para las peticiones de escritura.
        // Hay que volver a llamarlo tras login y logout, porque el token está ligado a la identidad.
        public static async Task RefreshAntiforgeryTokenAsync(this HttpClient client, CancellationToken cancellationToken)
        {
            var response = await client.GetFromJsonAsync<AntiforgeryTokenResponse>("/api/auth/antiforgery", cancellationToken);

            client.DefaultRequestHeaders.Remove(AntiforgeryHeaderName);
            client.DefaultRequestHeaders.Add(AntiforgeryHeaderName, response!.Token);
        }

        // Flujo completo, como lo hace el Playground: token → login (recibe la cookie) → token nuevo.
        // El segundo token es obligatorio: el anterior estaba ligado al usuario anónimo.
        public static async Task LoginAsAsync(this HttpClient client, string email, CancellationToken cancellationToken)
        {
            await client.RefreshAntiforgeryTokenAsync(cancellationToken);

            var response = await client.PostAsJsonAsync(
                "/api/auth/login",
                new LoginRequest(email, TestUsers.Password),
                cancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            await client.RefreshAntiforgeryTokenAsync(cancellationToken);
        }
    }
}
