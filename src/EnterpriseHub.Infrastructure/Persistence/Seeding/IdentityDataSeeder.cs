using EnterpriseHub.Application.Abstractions.Identity;
using EnterpriseHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseHub.Infrastructure.Persistence.Seeding
{
    // Roles y usuarios iniciales: es lo único que se siembra en Azure (con --seed-users). Sin envíos de muestra.
    public static class IdentityDataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            await using var scope = services.CreateAsyncScope();
            var provider = scope.ServiceProvider;

            var password = provider.GetRequiredService<IConfiguration>()["Seed:UserPassword"]
                ?? throw new InvalidOperationException(
                    "No se encontró 'Seed:UserPassword' (User Secrets o variable de entorno Seed__UserPassword).");

            var roleManager = provider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
            var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in new[] { Roles.Admin, Roles.Operator })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole<Guid>(role)), role);
                }
            }

            await EnsureUserAsync(userManager, "admin@northwind.test", SeedOrganizations.NorthwindRetailId, Roles.Admin, password);
            await EnsureUserAsync(userManager, "operator@northwind.test", SeedOrganizations.NorthwindRetailId, Roles.Operator, password);
            await EnsureUserAsync(userManager, "admin@contoso.test", SeedOrganizations.ContosoHomeId, Roles.Admin, password);
            await EnsureUserAsync(userManager, "operator@contoso.test", SeedOrganizations.ContosoHomeId, Roles.Operator, password);
        }

        private static async Task EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            Guid organizationId,
            string role,
            string password)
        {
            if (await userManager.FindByEmailAsync(email) is not null)
            {
                return;
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                OrganizationId = organizationId
            };

            EnsureSucceeded(await userManager.CreateAsync(user, password), email);
            EnsureSucceeded(await userManager.AddToRoleAsync(user, role), email);
        }

        private static void EnsureSucceeded(IdentityResult result, string context)
        {
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Error al sembrar '{context}': {string.Join("; ", result.Errors.Select(e => e.Description))}");
            }
        }
    }
}