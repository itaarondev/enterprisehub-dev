namespace EnterpriseHub.Domain.Shipments
{
    public sealed class ShipmentTask
    {
        private ShipmentTask() { }

        public Guid Id { get; private set; }
        public Guid ShipmentId { get; private set; }
        public string Description { get; private set; } = string.Empty;
        public ShipmentTaskStatus Status { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        // internal: solo Shipment puede crear tareas.
        internal static ShipmentTask Create(string description, DateTimeOffset now) => new()
        {
            Description = description,
            Status = ShipmentTaskStatus.Pending,
            CreatedAt = now
        };

        public bool CanComplete() => Status == ShipmentTaskStatus.Pending;

        public void Complete()
        {
            if (!CanComplete())
            {
                throw new InvalidOperationException("La tarea ya está completada.");
            }

            Status = ShipmentTaskStatus.Completed;
        }
    }
}
