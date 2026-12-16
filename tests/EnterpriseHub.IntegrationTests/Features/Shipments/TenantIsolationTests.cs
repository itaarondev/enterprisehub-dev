using EnterpriseHub.IntegrationTests.Common;
using System.Net;

namespace EnterpriseHub.IntegrationTests.Features.Shipments
{
    public sealed class TenantIsolationTests(EnterpriseHubApiFactory factory)
    {
        [Fact]
        public async Task GetShipmentById_FromOtherOrganization_Returns404()
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            using var northwindClient = factory.CreateHttpsClient();
            using var contosoClient = factory.CreateHttpsClient();
            await northwindClient.LoginAsAsync(TestUsers.NorthwindAdmin, cancellationToken);
            await contosoClient.LoginAsAsync(TestUsers.ContosoAdmin, cancellationToken);
            var shipmentId = await northwindClient.CreateShipmentAsync(cancellationToken);

            var ownerResponse = await northwindClient.GetAsync($"{ShipmentRequests.BaseUrl}/{shipmentId}", cancellationToken);
            var otherTenantResponse = await contosoClient.GetAsync($"{ShipmentRequests.BaseUrl}/{shipmentId}", cancellationToken);

            // Control positivo: el envío existe para su dueño. Así el 404 solo puede venir del aislamiento.
            Assert.Equal(HttpStatusCode.OK, ownerResponse.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, otherTenantResponse.StatusCode);
        }
    }
}
