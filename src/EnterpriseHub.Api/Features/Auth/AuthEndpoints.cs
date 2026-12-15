using EnterpriseHub.Api.Features.Auth.GetAntiforgeryToken;
using EnterpriseHub.Api.Features.Auth.GetCurrentUser;
using EnterpriseHub.Api.Features.Auth.Login;
using EnterpriseHub.Api.Features.Auth.Logout;

namespace EnterpriseHub.Api.Features.Auth
{
    public static class AuthEndpoints
    {
        public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/auth").WithTags("Auth");

            group.MapGetAntiforgeryToken();
            group.MapLogin();
            group.MapLogout();
            group.MapGetCurrentUser();

            return app;
        }
    }
}
