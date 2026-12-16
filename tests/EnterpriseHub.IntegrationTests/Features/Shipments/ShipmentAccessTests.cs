using EnterpriseHub.IntegrationTests.Common;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;

namespace EnterpriseHub.IntegrationTests.Features.Shipments
{
    // Orden de controles: autorización (401/403) → antiforgery (400) → validación (400) → handler.
    public sealed class ShipmentAccessTests(EnterpriseHubApiFactory factory)
    {
        [Fact]
        public async Task GetShipments_Anonymous_Returns401()
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            using var client = factory.CreateHttpsClient();

            var response = await client.GetAsync(ShipmentRequests.BaseUrl, cancellationToken);

            // .NET 10 no redirige a una página de login en endpoints de API: devuelve 401 directamente.
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task DeleteShipment_Operator_Returns403()
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            using var client = factory.CreateHttpsClient();
            await client.LoginAsAsync(TestUsers.NorthwindOperator, cancellationToken);

            // Id inexistente a propósito: la autorización va antes que el handler, así que es 403 y no 404.
            var response = await client.DeleteAsync($"{ShipmentRequests.BaseUrl}/{Guid.NewGuid()}", cancellationToken);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task CreateShipment_WithoutAntiforgeryToken_Returns400()
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            using var client = factory.CreateHttpsClient();
            await client.LoginAsAsync(TestUsers.NorthwindOperator, cancellationToken);
            client.DefaultRequestHeaders.Remove(HttpClientExtensions.AntiforgeryHeaderName);

            // Cuerpo válido: el único motivo posible del 400 es el token que falta.
            var response = await client.PostAsJsonAsync(ShipmentRequests.BaseUrl, ShipmentRequests.NewShipment(), cancellationToken);
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(cancellationToken);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal("El token antiforgery falta o no es válido.", problem?.Detail);
        }
    }
}
