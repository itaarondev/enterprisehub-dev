using EnterpriseHub.Api.Features.Auth.GetCurrentUser;
using EnterpriseHub.Application.Abstractions.Identity;
using EnterpriseHub.IntegrationTests.Common;
using System.Net.Http.Json;

namespace EnterpriseHub.IntegrationTests.Features.Auth
{
    public sealed class LoginTests(EnterpriseHubApiFactory factory)
    {
        [Fact]
        public async Task Login_ValidCredentials_MeReturnsUserOrganizationAndRole()
        {
            var cancellationToken = TestContext.Current.CancellationToken;
            using var client = factory.CreateHttpsClient();
            await client.LoginAsAsync(TestUsers.ContosoOperator, cancellationToken);

            var me = await client.GetFromJsonAsync<CurrentUserResponse>("/api/auth/me", cancellationToken);

            Assert.NotNull(me);
            Assert.Equal(TestUsers.ContosoOperator, me.Email);
            Assert.Equal(TestOrganizations.ContosoHomeId, me.OrganizationId);
            Assert.Equal(Roles.Operator, Assert.Single(me.Roles));
        }
    }
}
