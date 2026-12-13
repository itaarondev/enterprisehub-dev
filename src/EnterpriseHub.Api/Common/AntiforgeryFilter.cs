using Microsoft.AspNetCore.Antiforgery;

namespace EnterpriseHub.Api.Common
{
    public sealed class AntiforgeryFilter(IAntiforgery antiforgery) : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            if (!await antiforgery.IsRequestValidAsync(context.HttpContext))
            {
                return TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    detail: "El token antiforgery falta o no es válido.");
            }

            return await next(context);
        }
    }
}