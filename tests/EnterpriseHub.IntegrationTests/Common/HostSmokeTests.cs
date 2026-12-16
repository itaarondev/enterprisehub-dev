using EnterpriseHub.Api.Features.Auth.GetAntiforgeryToken;
using EnterpriseHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace EnterpriseHub.IntegrationTests.Common
{
    // Pruebas de humo: confirman que el entorno de pruebas funciona antes de probar casos de negocio.
    public sealed class HostSmokeTests(EnterpriseHubApiFactory factory)
    {
        [Fact]
        public async Task Database_AfterStartup_HasAllMigrationsApplied()
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            await using var scope = factory.Services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var pending = await dbContext.Database.GetPendingMigrationsAsync(cancellationToken);
            var applied = await dbContext.Database.GetAppliedMigrationsAsync(cancellationToken);

            Assert.Empty(pending);
            Assert.Contains(applied, m => m.EndsWith("_AddIdentityAndOrganizations", StringComparison.Ordinal));
        }

        [Fact]
        public async Task GetAntiforgeryToken_OverHttps_ReturnsToken()
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            using var client = factory.CreateHttpsClient();

            var response = await client.GetAsync("/api/auth/antiforgery", cancellationToken);
            var body = await response.Content.ReadFromJsonAsync<AntiforgeryTokenResponse>(cancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.False(string.IsNullOrWhiteSpace(body?.Token));
        }
    }
}
