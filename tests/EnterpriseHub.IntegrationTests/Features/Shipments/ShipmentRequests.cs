using EnterpriseHub.Application.Features.Shipments.CreateShipment;
using System.Net;
using System.Net.Http.Json;

namespace EnterpriseHub.IntegrationTests.Features.Shipments
{
    internal static class ShipmentRequests
    {
        public const string BaseUrl = "/api/shipments";

        // Contrato público del 201: { "id": "..." }. Se lee como lo haría cualquier cliente externo.
        public sealed record CreatedResponse(Guid Id);

        // Fecha real: la API usa TimeProvider.System, así que "mañana" siempre es futuro.
        public static CreateShipmentCommand NewShipment() => new(
            "Lavadoras",
            "Planta Monterrey",
            "CEDIS Toluca",
            DateTimeOffset.UtcNow.AddDays(1));

        public static async Task<Guid> CreateShipmentAsync(this HttpClient client, CancellationToken cancellationToken)
        {
            var response = await client.PostAsJsonAsync(BaseUrl, NewShipment(), cancellationToken);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var created = await response.Content.ReadFromJsonAsync<CreatedResponse>(cancellationToken);
            return created!.Id;
        }
    }
}
