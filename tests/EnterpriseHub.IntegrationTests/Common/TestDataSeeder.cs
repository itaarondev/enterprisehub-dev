using EnterpriseHub.Application.Abstractions.Identity;
using EnterpriseHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseHub.IntegrationTests.Common
{
    // Siembra mínima: roles y los 4 usuarios. Sin envíos: cada prueba crea los suyos por la API.
    // No necesita ser idempotente porque cada ejecución arranca con una base de datos nueva.
    internal static class TestDataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            await using var scope = services.CreateAsyncScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in new[] { Roles.Admin, Roles.Operator })
            {
                EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole<Guid>(role)), role);
            }

            await CreateUserAsync(userManager, TestUsers.NorthwindAdmin, TestOrganizations.NorthwindRetailId, Roles.Admin);
            await CreateUserAsync(userManager, TestUsers.NorthwindOperator, TestOrganizations.NorthwindRetailId, Roles.Operator);
            await CreateUserAsync(userManager, TestUsers.ContosoAdmin, TestOrganizations.ContosoHomeId, Roles.Admin);
            await CreateUserAsync(userManager, TestUsers.ContosoOperator, TestOrganizations.ContosoHomeId, Roles.Operator);
        }

        private static async Task CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            Guid organizationId,
            string role)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                OrganizationId = organizationId
            };

            EnsureSucceeded(await userManager.CreateAsync(user, TestUsers.Password), email);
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
