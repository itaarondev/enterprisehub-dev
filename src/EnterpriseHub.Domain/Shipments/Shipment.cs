namespace EnterpriseHub.Domain.Shipments
{
    public sealed class Shipment
    {
        // Constructor para EF Core; desde fuera se crea con Shipment.Create(...)

        // Nadie fuera de la clase puede reasignar la lista ni modificarla directamente
        private readonly List<ShipmentTask> _tasks = [];

        // La capa de aplicación puede leer las tareas, pero para añadir una debe usar el método AddTask. Esto mantiene la integridad del agregado
        public IReadOnlyCollection<ShipmentTask> Tasks => _tasks;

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

        // Crea la tarea usando su propio factory
        public ShipmentTask AddTask(string description, DateTimeOffset now)
        {
            var task = ShipmentTask.Create(description, now);
            _tasks.Add(task); // añade a la lista interna.
            return task;
        }

        // switch de expresión
        // Mira el paquete (Status, next). Dependiendo de qué combinación de valores tenga, devuelve una cosa u otra
        // Status es el estado actual del envío (propiedad de la clase). Por ejemplo: Pending.
        // next es el estado al que queremos pasar. Por ejemplo: InTransit.
        public bool CanAdvanceTo(ShipmentStatus next) => (Status, next) switch
        {
            (ShipmentStatus.Pending, ShipmentStatus.InTransit) => true,
            (ShipmentStatus.InTransit, ShipmentStatus.Delivered) => true,
            _ => false
        };

        //  Es un comando que valida antes de mutar. Si la transición no es válida, lanza una excepción de dominio (InvalidOperationException). El estado Status solo cambia aquí.
        public void AdvanceTo(ShipmentStatus next)
        {
            if (!CanAdvanceTo(next))
            {
                throw new InvalidOperationException($"No se puede pasar de {Status} a {next}.");
            }

            Status = next;
        }

        // Soft delete. Solo marca IsDeleted = true, nunca borra físicamente
        public void Delete() => IsDeleted = true;
    }
}


/* 
public bool CanAdvanceTo(ShipmentStatus next)
{
    if (Status == ShipmentStatus.Pending && next == ShipmentStatus.InTransit)
        return true;
    
    if (Status == ShipmentStatus.InTransit && next == ShipmentStatus.Delivered)
        return true;
    
    return false;
}
 */