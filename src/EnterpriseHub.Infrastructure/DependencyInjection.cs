using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Application.Abstractions.Identity;
using EnterpriseHub.Infrastructure.Identity;
using EnterpriseHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseHub.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("EnterpriseHub")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión 'EnterpriseHub'.");

            // Registra el AppDbContext (la clase de Entity Framework) en el sistema de Inyección de Dependencias.
            // Configura Entity Framework para que hable con SQL Server usando esa cadena de conexión.
            // Por defecto, AddDbContext registra el contexto con un ciclo de vida Scoped (una instancia por cada petición HTTP)
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

            // Registra la interfaz IApplicationDbContext para que apunte a la implementación AppDbContext.
            services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());

            return services;
        }

        public static IServiceCollection AddDevelopmentCurrentUser(this IServiceCollection services)
        {
            services.AddScoped<ICurrentUser, DevelopmentCurrentUser>();
            return services;
        }
    }
}
