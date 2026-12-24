using Azure.Identity;
using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Application.Abstractions.Identity;
using EnterpriseHub.Infrastructure.Identity;
using EnterpriseHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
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

            var cookieLifetime = configuration.GetValue<TimeSpan?>("Auth:CookieLifetime")
                ?? throw new InvalidOperationException(
                    "No se encontró la configuración 'Auth:CookieLifetime'.");


            // Registra el AppDbContext (la clase de Entity Framework) en el sistema de Inyección de Dependencias.
            // Configura Entity Framework para que hable con SQL Server usando esa cadena de conexión.
            // Por defecto, AddDbContext registra el contexto con un ciclo de vida Scoped (una instancia por cada petición HTTP)
            // Reintentos ante errores transitorios: la base serverless tarda en reanudarse tras una pausa (error 40613, incluido en la lista de EF).
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString, sqlOptions => sqlOptions.EnableRetryOnFailure()));

            // Registra la interfaz IApplicationDbContext para que apunte a la implementación AppDbContext.
            services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<AppDbContext>());

            // cualquier clase en tu proyecto pueda inyectar IHttpContextAccessor
            // Esta interfaz es la que te permite leer los datos de la petición HTTP actual (como la cookie del usuario).
            services.AddHttpContextAccessor();

            // Cada vez que alguien pida la interfaz ICurrentUser, entrégale la clase HttpContextCurrentUser". Usa Scoped porque la identidad del usuario debe vivir solo durante esa petición HTTP.
            services.AddScoped<ICurrentUser, HttpContextCurrentUser>();

            // guardar en SQL las claves que cifran la cookie y el token CSRF
            // Sin persistencia, viven en el disco de la máquina o del contenedor, así que cada despliegue, reinicio de contenedor o instancia nueva invalidaría todas las sesiones
            // SetApplicationName hace que varias instancias, o los slots de App Service, compartan el mismo anillo de claves.
            // WARM CONSOLE: Es lo esperado en Development: las claves quedan en SQL sin cifrar. Mas adelante las protegeremos con Key Vault (ProtectKeysWithAzureKeyVault)
            // services.AddDataProtection().SetApplicationName("EnterpriseHub").PersistKeysToDbContext<AppDbContext>();            
            var dataProtection = services.AddDataProtection().SetApplicationName("EnterpriseHub").PersistKeysToDbContext<AppDbContext>();

            // En Azure, la clave que cifra el anillo de claves vive en Key Vault y la app accede con su Managed Identity, sin contraseñas.
            // Solo se activa si existe 'DataProtection:KeyVaultKeyId' (App Setting en App Service): en local, pruebas y Compose no se configura.
            // El identificador va SIN versión para que rotar la clave en Key Vault no obligue a cambiar la configuración.
            var keyVaultKeyId = configuration["DataProtection:KeyVaultKeyId"];
            if (!string.IsNullOrWhiteSpace(keyVaultKeyId))
            {
                dataProtection.ProtectKeysWithAzureKeyVault(
                    new Uri(keyVaultKeyId),
                    new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned)); // Por eso le diste el rol Key Vault Crypto User a la app (para que pueda hacer wrapKey/unwrapKey con la clave)
            }

            // Le dice a .NET que el mecanismo principal de autenticación será mediante cookies (no JWT, no Basic Auth). Registra los servicios internos para manejar las cookies de Identity.
            services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();

            // Registra el sistema de Identity usando tu clase ApplicationUser
            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true; // Dos usuarios no pueden tener el mismo correo.
                options.Lockout.MaxFailedAccessAttempts = 5; // Si un atacante (o el alumno) falla la contraseña 5 veces, 
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15); // la cuenta se bloquea por 15 minutos.
            })
                .AddRoles<IdentityRole<Guid>>() // Habilita el sistema de roles
                .AddEntityFrameworkStores<AppDbContext>() // Guarda los usuarios y roles en la base de datos usando el AppDbContext de EF Core
                .AddSignInManager() // Registra el SignInManager que usarás en el endpoint de Login.
                .AddClaimsPrincipalFactory<ApplicationUserClaimsPrincipalFactory>(); // Cuando crees la identidad del usuario, usa mi fábrica personalizada para inyectar el OrganizationId en la cookie

            // Configuración de la Cookie
            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.Name = "__Host-EnterpriseHub"; // El nombre de la cookie que verás en Chrome DevTools.
                options.Cookie.HttpOnly = true; // Bloquea que JavaScript pueda leer la cookie (evita robo por XSS).
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // La cookie solo viaja por HTTPS (evita interceptación en texto plano).
                options.Cookie.SameSite = SameSiteMode.Strict; // La cookie solo se envía si la petición nace desde tu mismo dominio. Esto es tu principal defensa contra ataques CSRF.
                options.ExpireTimeSpan = cookieLifetime; // Cuánto tiempo vive la cookie
                options.SlidingExpiration = true; // Si el usuario está activo, cuando pase la mitad del tiempo de vida de la cookie, se renovará automáticamente su tiempo de expiración
            });

            return services;
        }



        //public static IServiceCollection AddDevelopmentCurrentUser(this IServiceCollection services)
        //{
        //    services.AddScoped<ICurrentUser, DevelopmentCurrentUser>();
        //    return services;
        //}
    }
}
