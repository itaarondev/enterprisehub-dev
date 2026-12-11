using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Application.Abstractions.Identity;
using EnterpriseHub.Domain.Shipments;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHub.Infrastructure.Persistence
{
    // primary constructor
    // AppDbContext tienen una responsabilidad única, se implementan directamente y no necesitan ser heredadas (por eso sealed)
    public sealed class AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUser currentUser) : DbContext(options), IApplicationDbContext
    {
        public DbSet<Shipment> Shipments => Set<Shipment>();


        // Usamos una propiedad (=>) y no una variable local.
        // Si usáramos una variable capturada, EF Core la congelaría en caché 
        // al construir el modelo, causando que todos los usuarios vean los datos 
        // de la primera organización. Al usar la propiedad del contexto, 
        // EF Core la evalúa dinámicamente en cada consulta (Scoped).
        private Guid CurrentOrganizationId => currentUser.OrganizationId;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Lo que hace es escanear todo el proyecto de Infrastructure buscando clases que implementen IEntityTypeConfiguration<T>.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // Definir los dos filtros al final de OnModelCreating
            modelBuilder.Entity<Shipment>()
                .HasQueryFilter(QueryFilterNames.Tenant, s => s.OrganizationId == CurrentOrganizationId) // Filtro de Inquilino
                .HasQueryFilter(QueryFilterNames.SoftDelete, s => !s.IsDeleted); // Dame las entidades donde NO esté borrado" (es decir, donde IsDeleted sea false)
        }
    }
}


/*
 { get; set; } = "Quiero una caja para guardar un valor en memoria."
 => ... = "No quiero una caja, quiero calcular o delegar el valor cada vez que me leas."
 */