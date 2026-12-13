using EnterpriseHub.Application.Abstractions.Identity;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace EnterpriseHub.Infrastructure.Identity
{
    internal sealed class HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
    {
        public Guid OrganizationId
        {
            get
            {
                var value = httpContextAccessor.HttpContext?.User.FindFirstValue(CustomClaimTypes.OrganizationId);

                return Guid.TryParse(value, out var organizationId)
                    ? organizationId
                    : throw new InvalidOperationException("La identidad actual no contiene un claim 'organization_id' válido.");
            }
        }
    }
}

/*
 * si alguien olvida proteger un endpoint, el fallo se ve (un 500 en los logs) en lugar de devolver en silencio una lista vacía
 */