using FluentValidation;

namespace EnterpriseHub.Api.Common
{
    public sealed class ValidationFilter<TRequest> : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            // El filtro es genérico (<TRequest>).
            // Busca en los argumentos que el cliente envió a la API (el cuerpo del JSON) el que coincida con el tipo de dato esperado (por ejemplo, tu CreateShipmentCommand).
            // Si no lo encuentra, request será null.
            var request = context.Arguments.OfType<TRequest>().FirstOrDefault();

            if (request is null)
            {
                return TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    detail: "El cuerpo de la petición es obligatorio.");
            }

            // Aquí está la magia.
            // El filtro le pide al contenedor de Inyección de Dependencias (DI) de .NET que le entregue el validador correspondiente para ese TRequest.
            // Recuerda que en el archivo anterior (DependencyInjection.cs) registramos masivamente todos los validadores.
            var validator = context.HttpContext.RequestServices.GetRequiredService<IValidator<TRequest>>();

            // Ejecuta las reglas de FluentValidation de forma asíncrona.
            // ¡Fíjate que le pasa context.HttpContext.RequestAborted! Eso es el CancellationToken del que hablamos antes.
            // Si el usuario cancela la petición, la validación se detiene.
            var result = await validator.ValidateAsync(request, context.HttpContext.RequestAborted);

            // Si result.IsValid es falso,
            // devuelve un TypedResults.ValidationProblem() con el diccionario de errores (campo -> mensaje de error).
            // Esto genera automáticamente un 400 Bad Request con el formato estándar de errores de validación de ASP.NET Core.
            if (!result.IsValid)
            {
                return TypedResults.ValidationProblem(result.ToDictionary());
            }

            // Si todo está bien, deja pasar la petición al Endpoint original.
            return await next(context);
        }
    }
}
