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
            // Lo que hace es escanear todo el proyecto de Infrastructure buscando clases que implementen IEntityTypeConfiguration<T>.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
