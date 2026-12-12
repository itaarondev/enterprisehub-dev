using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Application.Common;
using EnterpriseHub.Domain.Shipments;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHub.Application.Features.Shipments.UpdateShipmentStatus
{
    // El id viaja en la ruta (D7); el cuerpo de la petición es solo el nuevo estado.
    public sealed record UpdateShipmentStatusCommand(ShipmentStatus Status);

    // IsInEnum: sin esta regla, ?status=99 o {"status":99} pasarían la deserialización.
    public sealed class UpdateShipmentStatusCommandValidator : AbstractValidator<UpdateShipmentStatusCommand>
    {
        public UpdateShipmentStatusCommandValidator()
        {
            RuleFor(c => c.Status).IsInEnum();
        }
    }

    public sealed class UpdateShipmentStatusHandler(IApplicationDbContext db)
    {
        public async Task<Result> Handle(Guid shipmentId, UpdateShipmentStatusCommand command, CancellationToken cancellationToken)
        {
            // Con seguimiento (sin AsNoTracking): vamos a modificar la entidad.
            // Los filtros Tenant y SoftDelete se aplican solos: otro tenant o borrado = no existe.
            var shipment = await db.Shipments.FirstOrDefaultAsync(s => s.Id == shipmentId, cancellationToken);

            if (shipment is null)
            {
                return ShipmentErrors.NotFound;
            }

            if (!shipment.CanAdvanceTo(command.Status))
            {
                return ShipmentErrors.InvalidStatusTransition(shipment.Status, command.Status);
            }

            shipment.AdvanceTo(command.Status);
            await db.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }

}
