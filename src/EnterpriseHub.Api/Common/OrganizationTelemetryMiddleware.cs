using EnterpriseHub.Application.Abstractions.Identity;
using System.Diagnostics;

namespace EnterpriseHub.Api.Common
{
    // Añade la organización del usuario como etiqueta de la actividad (span) de la petición en curso.
    // En Application Insights aparece como dimensión: permite filtrar errores y lentitud por organización.
    // Solo el identificador (GUID): ni correo ni nombre de usuario.
    // Activity.Current es null si no hay instrumentación activa (Development y pruebas), y entonces no hace nada.
    internal sealed class OrganizationTelemetryMiddleware(RequestDelegate next)
    {
        // ICurrentUser es Scoped: por eso se recibe en InvokeAsync y no en el constructor del middleware, que vive toda la app.
        public async Task InvokeAsync(HttpContext httpContext, ICurrentUser currentUser)
        {
            // Los anónimos (login, antiforgery) no tienen claim de organización: ICurrentUser lanzaría una excepción.
            if (httpContext.User.Identity?.IsAuthenticated == true)
            {
                Activity.Current?.SetTag("organization_id", currentUser.OrganizationId.ToString());
            }

            await next(httpContext);
        }
    }
}
