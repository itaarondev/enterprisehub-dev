using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Domain.Shipments;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHub.Infrastructure.Persistence
{
    public sealed class AppDbContext(DbContextOptions<AppDbContext> options): DbContext(options), IApplicationDbContext
    {
        public DbSet<Shipment> Shipments => Set<Shipment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
