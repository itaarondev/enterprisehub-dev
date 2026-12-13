namespace EnterpriseHub.Domain.Organizations
{
    public sealed class Organization
    {
        private Organization() { }

        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
    }
}
