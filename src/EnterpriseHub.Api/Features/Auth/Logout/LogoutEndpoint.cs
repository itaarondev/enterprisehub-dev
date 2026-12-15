using EnterpriseHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace EnterpriseHub.Api.Features.Auth.Logout
{
    public static class LogoutEndpoint
    {
        // Es un método de extensión sobre RouteGroupBuilder Expone la ruta /logout
        public static RouteGroupBuilder MapLogout(this RouteGroupBuilder group)
        {
            // Es POST y no GET para que pase por la validación CSRF: un <img src="/api/auth/logout"> en otro sitio no puede cerrar tu sesión.
            // Al ser POST (y estar dentro del grupo protegido por AntiforgeryFilter), el atacante no puede cerrar la sesión de la víctima.
            group.MapPost("/logout", HandleAsync)
                .RequireAuthorization(); //  Exige que el usuario esté autenticado para poder hacer logout

            return group;
        }

        // tipo de retorno es simple
        // No hay casos de error de negocio aquí: si no está autenticado, el middleware de autorización lo corta antes de que llegue al handler (con 401), y si está autenticado, el logout siempre funciona
        private static async Task<NoContent> HandleAsync(SignInManager<ApplicationUser> signInManager)
        {
            // SignOutAsync borra la cookie de autenticación enviando un Set-Cookie con la cookie expirada (fecha en el pasado), y también limpia el estado de la sesión en el servidor (si lo hubiera)
            await signInManager.SignOutAsync();

            // No hay cuerpo de respuesta, solo confirma que el logout fue exitoso.
            return TypedResults.NoContent();
        }
    }
}
