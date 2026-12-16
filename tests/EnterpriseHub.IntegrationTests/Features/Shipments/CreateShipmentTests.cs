using EnterpriseHub.IntegrationTests.Common;
using System.Net;
using System.Net.Http.Json;

namespace EnterpriseHub.IntegrationTests.Features.Shipments
{
    public sealed class CreateShipmentTests(EnterpriseHubApiFactory factory)
    {
        // Status como string: la API serializa los enum como texto (JsonStringEnumConverter).
        private sealed record ShipmentDetails(Guid Id, string Description, string Status);

        [Fact]
        public async Task CreateShipment_ValidCommand_CanBeReadThroughLocation()
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            using var client = factory.CreateHttpsClient();
            await client.LoginAsAsync(TestUsers.NorthwindOperator, cancellationToken);
            var command = ShipmentRequests.NewShipment();

            var createResponse = await client.PostAsJsonAsync(ShipmentRequests.BaseUrl, command, cancellationToken);
            var created = await createResponse.Content.ReadFromJsonAsync<ShipmentRequests.CreatedResponse>(cancellationToken);
            var getResponse = await client.GetAsync(createResponse.Headers.Location, cancellationToken);
            var shipment = await getResponse.Content.ReadFromJsonAsync<ShipmentDetails>(cancellationToken);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            Assert.NotNull(created);
            Assert.NotNull(shipment);
            Assert.Equal(created.Id, shipment.Id);
            Assert.Equal(command.Description, shipment.Description);
            Assert.Equal("Pending", shipment.Status);
        }
    }
}
