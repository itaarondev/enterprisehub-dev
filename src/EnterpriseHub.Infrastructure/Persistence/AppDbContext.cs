using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Application.Abstractions.Identity;
using EnterpriseHub.Domain.Shipments;
using EnterpriseHub.Infrastructure.Identity;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHub.Infrastructure.Persistence
{
    // primary constructor
    // AppDbContext tienen una responsabilidad única, se implementan directamente y no necesitan ser heredadas (por eso sealed)
    public sealed class AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUser currentUser) //: DbContext(options), IApplicationDbContext
        : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options), IApplicationDbContext, IDataProtectionKeyContext
    {
        public DbSet<Shipment> Shipments => Set<Shipment>();
        public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

        // Usamos una propiedad (=>) y no una variable local.
        // Si usáramos una variable capturada, EF Core la congelaría en caché 
        // al construir el modelo, causando que todos los usuarios vean los datos 
        // de la primera organización. Al usar la propiedad del contexto, 
        // EF Core la evalúa dinámicamente en cada consulta (Scoped).
        private Guid CurrentOrganizationId => currentUser.OrganizationId;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // va primero. Ahí Identity configura sus tablas, claves e índices. Si lo omites,
            // la migración falla con un error del tipo «IdentityUserLogin<Guid> requires a primary key». Si lo llamas al final, podría sobrescribir tus configuraciones.
            base.OnModelCreating(modelBuilder);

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

Cuando configuras IdentityDbContext<ApplicationUser, ...>, le dices a EF Core: "No uses la tabla de usuarios genérica; usa mi clase ApplicationUser,
que además de lo básico, tiene un OrganizationId
ApplicationUser: Tu entidad personalizada de usuario (que hereda de IdentityUser).
IdentityRole<Guid>: Le dice a Identity que las claves primarias de los roles serán de tipo Guid (en lugar del string que usa por defecto).
Guid: Le dice a Identity que la clave primaria del usuario también será un Guid.
(options): Pasa las opciones de configuración de EF Core (la cadena de conexión, proveedor de SQL Server, etc.) a la clase base.

// IDataProtectionKeyContext Al implementarla, EF Core sabe que este contexto tiene permiso para guardar las claves de Data Protection en la base de datos

"Soy AppDbContext. Heredo todo el poder de Identity para manejar usuarios y roles. Prometo cumplir el contrato de mi capa de Aplicación (IApplicationDbContext) 
y el contrato para guardar las claves de seguridad (IDataProtectionKeyContext), y además tengo un filtro dinámico que lee la organización del usuario actual en tiempo real."
 */