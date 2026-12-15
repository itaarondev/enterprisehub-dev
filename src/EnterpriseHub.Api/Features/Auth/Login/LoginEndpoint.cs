using EnterpriseHub.Api.Common;
using EnterpriseHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace EnterpriseHub.Api.Features.Auth.Login
{
    public sealed record LoginRequest(string Email, string Password);

    public static class LoginEndpoint
    {
        // Es un método de extensión sobre RouteGroupBuilder Expone la ruta /login
        public static RouteGroupBuilder MapLogin(this RouteGroupBuilder group)
        {
            group.MapPost("/login", HandleAsync)
                .RequireRateLimiting(RateLimitPolicies.Login);

            return group;
        }

        private static async Task<Results<NoContent, ProblemHttpResult>> HandleAsync(LoginRequest request, SignInManager<ApplicationUser> signInManager)
        {
            // si dejaras pasar un email vacío, Identity podría lanzar una excepción no controlada y terminar en un 500 Internal Server Error
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                // Aquí lo atajamos y devolvemos un 401 (credenciales inválidas).
                return InvalidCredentials();
            }

            var result = await signInManager.PasswordSignInAsync(
                request.Email,
                request.Password,
                isPersistent: false, // Muy importante. Le dice a Identity que la cookie será una cookie de sesión, sin fecha Expires en el navegador. Se borra al cerrar el navegador
                lockoutOnFailure: true); // Activa el bloqueo de cuenta si falla la contraseña. Respeta los 5 intentos y 15 minutos que configuraste en AddIdentityCore

            if (!result.Succeeded)
            {
                return InvalidCredentials();
            }

            // No devuelve cuerpo, solo el Set-Cookie en las cabeceras de respuesta (que el navegador guarda automáticamente)
            // PasswordSignInAsync Lo hace internamente dentro del framework de ASP.NET Core Identity.
            // El cliente no necesita saber nada más.
            return TypedResults.NoContent();
        }

        private static ProblemHttpResult InvalidCredentials() =>
            TypedResults.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                detail: "Credenciales inválidas.");
    }
}

/*
 RequireRateLimiting: Aplica la política de limitación de tasa que definiste antes. 
Si un atacante intenta hacer fuerza bruta (probar 1000 contraseñas por segundo), 
el servidor cortará las peticiones excesivas de esa IP con un 429 Too Many Requests. 
Es la primera barrera contra ataques de diccionario.
 */