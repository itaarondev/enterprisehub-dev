using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Application.Common;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHub.Application.Features.Shipments.CreateShipmentTask
{
    public sealed record CreateShipmentTaskCommand(string Description);

    public sealed class CreateShipmentTaskCommandValidator : AbstractValidator<CreateShipmentTaskCommand>
    {
        public CreateShipmentTaskCommandValidator()
        {
            RuleFor(c => c.Description).NotEmpty().MaximumLength(200);
        }
    }

    public sealed class CreateShipmentTaskHandler(IApplicationDbContext db, TimeProvider timeProvider)
    {
        public async Task<Result<Guid>> Handle(Guid shipmentId, CreateShipmentTaskCommand command, CancellationToken cancellationToken)
        {
            // Con seguimiento: vamos a modificar el agregado.
            // Si el envío es de otra organización o está borrado, el filtro lo oculta: 404.
            var shipment = await db.Shipments.FirstOrDefaultAsync(s => s.Id == shipmentId, cancellationToken);

            if (shipment is null)
            {
                return ShipmentErrors.NotFound;
            }

            var task = shipment.AddTask(command.Description, timeProvider.GetUtcNow());
            await db.SaveChangesAsync(cancellationToken);

            // EF Core genera el Id al guardar, por eso lo leemos después de SaveChanges.
            return task.Id;
        }
    }
}
