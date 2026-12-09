namespace EnterpriseHub.Domain.Shipments
{
    public sealed class Shipment
    {
        // Constructor para EF Core; desde fuera se crea con Shipment.Create(...)
        private Shipment() { }

        public Guid Id { get; private set; }
        public Guid OrganizationId { get; private set; }
        public string Description { get; private set; } = null!;
        public string Origin { get; private set; } = null!;
        public string Destination { get; private set; } = null!;
        public DateTimeOffset ScheduledDeliveryAt { get; private set; }
        public ShipmentStatus Status { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public bool IsDeleted { get; private set; }

        public static Shipment Create(
            Guid organizationId,
            string description,
            string origin,
            string destination,
            DateTimeOffset scheduledDeliveryAt,
            DateTimeOffset createdAt)
        {
            return new Shipment
            {
                OrganizationId = organizationId,
                Description = description,
                Origin = origin,
                Destination = destination,
                ScheduledDeliveryAt = scheduledDeliveryAt,
                Status = ShipmentStatus.Pending,
                CreatedAt = createdAt
            };
        }
    }
}
