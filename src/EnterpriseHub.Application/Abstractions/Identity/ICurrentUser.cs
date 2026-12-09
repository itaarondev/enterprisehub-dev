namespace EnterpriseHub.Application.Abstractions.Identity
{
    public interface ICurrentUser
    {
        Guid OrganizationId { get; }
    }
}
