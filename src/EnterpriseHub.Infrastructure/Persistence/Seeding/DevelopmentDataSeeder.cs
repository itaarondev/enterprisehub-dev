using EnterpriseHub.Domain.Shipments;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseHub.Infrastructure.Persistence.Seeding
{
    public static class DevelopmentDataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            // Roles y usuarios: la misma lógica que usa --seed-users en Azure.
            await IdentityDataSeeder.SeedAsync(services);

            await using var scope = services.CreateAsyncScope();
            var provider = scope.ServiceProvider;

            var dbContext = provider.GetRequiredService<AppDbContext>();
            var timeProvider = provider.GetRequiredService<TimeProvider>();

            await EnsureContosoShipmentsAsync(dbContext, timeProvider);
        }

        private static async Task EnsureContosoShipmentsAsync(AppDbContext dbContext, TimeProvider timeProvider)
        {
            var hasShipments = await dbContext.Shipments
                .IgnoreQueryFilters()
                .AnyAsync(s => s.OrganizationId == SeedOrganizations.ContosoHomeId);

            if (hasShipments)
            {
                return;
            }

            var now = timeProvider.GetUtcNow();

            for (var i = 1; i <= 5; i++)
            {
                dbContext.Shipments.Add(Shipment.Create(
                    SeedOrganizations.ContosoHomeId,
                    $"Refrigeradores, lote {i}",
                    "Planta Monterrey",
                    "CEDIS Toluca",
                    now.AddDays(i),
                    now));
            }

            await dbContext.SaveChangesAsync();
        }
    }
}