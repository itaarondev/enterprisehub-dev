using EnterpriseHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Claims;

namespace EnterpriseHub.Api.Features.Auth.GetCurrentUser
{
    public sealed record CurrentUserResponse(Guid UserId, string Email, Guid OrganizationId, IReadOnlyCollection<string> Roles);

    // Este endpoint sirve para que el cliente sepa quién es el usuario que está logueado actualmente
    public static class GetCurrentUserEndpoint
    {
        // Es un método de extensión sobre RouteGroupBuilder Expone la ruta GET /me
        public static RouteGroupBuilder MapGetCurrentUser(this RouteGroupBuilder group)
        {
            // Es un GET, porque solo lee información (no modifica nada, no necesita antiforgery).
            group.MapGet("/me", Handle)
                .RequireAuthorization();

            return group;
        }

        private static Ok<CurrentUserResponse> Handle(ClaimsPrincipal user)
        {
            var response = new CurrentUserResponse(
                Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!), // El ID del usuario (el Guid). Se convierte con Guid.Parse
                user.FindFirstValue(ClaimTypes.Email)!, // El correo del usuario.
                Guid.Parse(user.FindFirstValue(CustomClaimTypes.OrganizationId)!), // El claim personalizado que inyectaste en ApplicationUserClaimsPrincipalFactory
                user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray()); // Usa FindAll (porque un usuario puede tener varios roles) y los convierte a un arreglo.

            return TypedResults.Ok(response);
        }
    }
}

/*
 ASP.NET Core inyecta automáticamente el ClaimsPrincipal user, que se reconstruye a partir de la cookie descifrada en cada petición. No hay ningún DbContext ni UserManager aquí.

!  le dice al compilador: "Confía en mí, esto no es null". Podría parecer peligroso, pero la imagen te da la justificación:
.RequireAuthorization()
Tu fábrica de claims siempre emite esos claims
Por lo tanto, esos valores no serán null en tiempo de ejecución.


¿Por qué no consulta la base de datos?
Porque la cookie ya tiene todo lo que necesitas.

 */