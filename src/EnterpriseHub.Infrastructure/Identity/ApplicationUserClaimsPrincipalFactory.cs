using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace EnterpriseHub.Infrastructure.Identity
{
    internal sealed class ApplicationUserClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IOptions<IdentityOptions> options)
        : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole<Guid>>(userManager, roleManager, options)
    {
        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            // 1. Llama a la clase base para que haga su trabajo (id, email, roles, etc.)
            var identity = await base.GenerateClaimsAsync(user);

            // 2. Tú añades el tuyo:
            identity.AddClaim(new Claim(CustomClaimTypes.OrganizationId, user.OrganizationId.ToString()));

            // 3. Devuelves la identidad completa
            return identity;
        }
    }
}

/*
 * UserManager: Para buscar datos del usuario si la clase base los necesita.
 * RoleManager: Para saber qué roles tiene el usuario.
 * IOptions<IdentityOptions>: Para leer la configuración de Identity (por ejemplo, si exige email confirmado o no).
 * Y se los pasamos a la clase base usando : base(userManager, roleManager, options).
 * la clase base (UserClaimsPrincipalFactory) ya añade el id, el email, el security stamp y los roles
 */