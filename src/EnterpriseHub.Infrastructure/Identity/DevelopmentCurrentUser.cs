using EnterpriseHub.Application.Abstractions.Identity;

namespace EnterpriseHub.Infrastructure.Identity
{
    /// <summary>
    /// Implementación TEMPORAL solo para Development (Módulos 2-3).
    /// En el Módulo 4 se sustituye por una que lee el claim OrganizationId.
    /// </summary>
    internal sealed class DevelopmentCurrentUser : ICurrentUser
    {
        public static readonly Guid DevelopmentOrganizationId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        public Guid OrganizationId => DevelopmentOrganizationId;
    }
}
