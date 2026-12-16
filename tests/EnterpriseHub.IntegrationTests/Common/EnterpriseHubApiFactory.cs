using EnterpriseHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MsSql;
using Microsoft.AspNetCore.TestHost;

namespace EnterpriseHub.IntegrationTests.Common
{
    // Una sola instancia para todo el ensamblado (AssemblyFixture): un contenedor y un host compartidos.
    public sealed class EnterpriseHubApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        // Misma imagen que compose.yaml: las pruebas usan el mismo motor que el desarrollo local.
        private readonly MsSqlContainer _sqlContainer =
            new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

        public async ValueTask InitializeAsync()
        {
            await _sqlContainer.StartAsync();

            // Acceder a Services construye el host: aquí se ejecuta Program.cs con la configuración de prueba.
            await using var scope = Services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Solo en pruebas: crea la base de datos y aplica todas las migraciones (incluidas las organizaciones de HasData).
            await dbContext.Database.MigrateAsync();

            await TestDataSeeder.SeedAsync(Services);
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // El contenedor apunta a master; usamos una base de datos propia que MigrateAsync crea.
            var connectionString = new SqlConnectionStringBuilder(_sqlContainer.GetConnectionString())
            {
                InitialCatalog = "EnterpriseHubTests"
            }.ConnectionString;

            // Testing: no ejecuta DevelopmentDataSeeder ni Scalar, y no carga User Secrets.
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:EnterpriseHub", connectionString);
            builder.ConfigureTestServices(services => services.AddSingleton<IStartupFilter, TestClientIpStartupFilter>());
        }

        private int _clientCount;
        // https obligatorio: con SecurePolicy=Always, antiforgery rechaza peticiones http
        // y CookieContainer no reenvía cookies Secure (__Host-) por http.
        // Cada cliente recibe su propia IP para tener su propia partición del rate limiting.
        public HttpClient CreateHttpsClient()
        {
            var client = CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

            var number = Interlocked.Increment(ref _clientCount);
            client.DefaultRequestHeaders.Add(TestClientIpStartupFilter.HeaderName, $"10.0.{number / 256 % 256}.{number % 256}");

            return client;
        }

        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
            await _sqlContainer.DisposeAsync();
        }
    }
}
