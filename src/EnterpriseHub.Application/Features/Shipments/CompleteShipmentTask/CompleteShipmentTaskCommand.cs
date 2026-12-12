using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHub.Application.Features.Shipments.CompleteShipmentTask
{
    public sealed record CompleteShipmentTaskCommand(Guid ShipmentId, Guid TaskId);

    public sealed class CompleteShipmentTaskHandler(IApplicationDbContext db)
    {
        public async Task<Result> Handle(CompleteShipmentTaskCommand command, CancellationToken cancellationToken)
        {
            // Include filtrado: trae el envío y solo la tarea pedida, no todas.
            // Con seguimiento, porque vamos a modificar la tarea.
            // Los filtros Tenant y SoftDelete se aplican al envío.
            var shipment = await db.Shipments
                .Include(s => s.Tasks.Where(t => t.Id == command.TaskId))
                .FirstOrDefaultAsync(s => s.Id == command.ShipmentId, cancellationToken);

            if (shipment is null)
            {
                return ShipmentErrors.NotFound;
            }

            // Si la tarea no pertenece a este envío, no está en la colección cargada.
            var task = shipment.Tasks.FirstOrDefault();

            if (task is null)
            {
                return ShipmentErrors.TaskNotFound;
            }

            if (!task.CanComplete())
            {
                return ShipmentErrors.TaskAlreadyCompleted;
            }

            task.Complete();
            await db.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
