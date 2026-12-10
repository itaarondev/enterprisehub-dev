using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseHub.Api.Common
{
    // GlobalException y su trabajo es interceptar cualquier excepción que ocurra en tu aplicación y transformarla en una respuesta HTTP limpia y estandarizada

    // IExceptionHandler: Es una interfaz nativa de .NET (desde .NET 8) que permite centralizar el manejo de errores sin tener que usar try/catch en cada endpoint.
    // logger: Para guardar los errores en la consola o en herramientas como Serilog/App Insights
    // problemDetailsService: El servicio que genera el JSON de error bajo el estándar (RFC 9457) que ya conocemos
    // environment: Para saber si la aplicación está en Desarrollo o en Producción (esto es clave, como veremos abajo)
    internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetailsService, IHostEnvironment environment) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (statusCode, title) = exception switch
            {
                // Si es un BadHttpRequestException (un error del cliente, como enviar un JSON mal formado o un tipo de dato incorrecto): Lo mapea a un código 400 (o el que traiga la excepción) y le pone un título en español.
                BadHttpRequestException badRequest => (badRequest.StatusCode, "La petición no es válida."),
                _ =>
                    (StatusCodes.Status500InternalServerError, "Ocurrió un error inesperado.")
                //  _ comodín 
                // Para cualquier otra excepción (el _): Asume que es un error del servidor, le asigna un 500 Internal Server Error
            };

            // Solo registra en los logs como Error si el código es 500 o superior.
            // Porque los errores 400 (como un JSON mal enviado por el usuario) son "culpa del cliente", no de tu sistema.
            // No quieres llenar tus logs de alertas rojas por usuarios que se equivocan al escribir. Pero un 500 sí significa que tu código falló,
            // y necesitas saberlo con urgencia (incluyendo el método HTTP y la ruta para rastrearlo).
            if (statusCode >= StatusCodes.Status500InternalServerError)
            {
                logger.LogError(
                    exception,
                    "Error no controlado en {Method} {Path}",
                    httpContext.Request.Method,
                    httpContext.Request.Path);
            }

            httpContext.Response.StatusCode = statusCode;

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title
            };

            // En Desarrollo: Como estás programando, sí quieres ver el exception.Message real para saber qué arreglar.
            if (environment.IsDevelopment())
            {
                problem.Detail = exception.Message;
            }

            // En Producción: El JSON solo mostrará el título genérico ("Ocurrió un error inesperado").
            // El Detail queda vacío. Esto es por seguridad: nunca quieres que un usuario malicioso vea el mensaje interno de la excepción
            // (que podría revelar nombres de tablas de la base de datos o rutas del servidor).

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception, // Esto es información INTERNA que le pasas al framework. IProblemDetailsService utiliza esta propiedad para sus procesos internos (logging o Telemetria)
                ProblemDetails = problem // Esto es lo que el cliente VA A VER en el JSON
            });
        }
    }
}
