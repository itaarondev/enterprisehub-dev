using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EnterpriseHub.Api.Features.Auth.GetAntiforgeryToken
{
    // Es un record inmutable que representa el cuerpo JSON que devolverá el endpoint
    public sealed record AntiforgeryTokenResponse(string Token);

    // Esta slice es la encargada de entregarle al cliente (el HTML Playground o Bruno) el token antiforgery que necesitará para hacer peticiones de escritura (POST, PATCH, DELETE)
    public static class GetAntiforgeryTokenEndpoint
    {
        // Es un método de extensión sobre RouteGroupBuilder Expone la ruta GET /antiforgery
        public static RouteGroupBuilder MapGetAntiforgeryToken(this RouteGroupBuilder group)
        {
            group.MapGet("/antiforgery", Handle);

            return group;
        }

        // Minimal API inyecta automáticamente
        // HttpContext (la petición actual)
        // servicio IAntiforgery 
        private static Ok<AntiforgeryTokenResponse> Handle(HttpContext httpContext, IAntiforgery antiforgery)
        {
            // GetAndStoreTokens hace dos cosas
            // 1. Genera un par de tokens (el Request Token y el Cookie Token)
            // 2. Adjunta la cookie antiforgery a la respuesta HTTP (le añade el header Set-Cookie: __Host-EnterpriseHub.Antiforgery=...).
            //    Esto es lo que hace que el navegador reciba la cookie que usará después para comparar.
            var tokens = antiforgery.GetAndStoreTokens(httpContext);

            // tokens.RequestToken: El que el cliente debe copiar y enviar en la cabecera X-XSRF-TOKEN en la siguiente petición.
            return TypedResults.Ok(new AntiforgeryTokenResponse(tokens.RequestToken!));
        }
    }
}

/*
 estas slices viven solo en Api, porque autenticar es un asunto HTTP/Identity y no un caso de uso de negocio. Por eso no tienen handler en Application.

¿Por qué? Porque emitir un token de seguridad es un asunto puramente HTTP (del framework ASP.NET Core), 
no es una regla de negocio logística (no es un "caso de uso" del dominio). 
No tiene sentido que la capa de Application se entere de esto.
 */