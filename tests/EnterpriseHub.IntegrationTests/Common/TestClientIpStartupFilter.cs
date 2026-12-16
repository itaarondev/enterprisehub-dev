using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using System.Net;

namespace EnterpriseHub.IntegrationTests.Common
{
    // Solo existe en pruebas: TestServer no tiene conexión TCP real, así que RemoteIpAddress es null.
    // Este middleware asigna la IP que cada cliente de prueba declara en un header.
    internal sealed class TestClientIpStartupFilter : IStartupFilter
    {
        public const string HeaderName = "X-Test-Client-Ip";

        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            // Se registra antes que todo el pipeline de Program.cs, incluido UseRateLimiter.
            app.Use(async (context, nextMiddleware) =>
            {
                if (IPAddress.TryParse(context.Request.Headers[HeaderName].ToString(), out var ip))
                {
                    context.Connection.RemoteIpAddress = ip;
                }

                await nextMiddleware(context);
            });

            next(app);
        };
    }
}
