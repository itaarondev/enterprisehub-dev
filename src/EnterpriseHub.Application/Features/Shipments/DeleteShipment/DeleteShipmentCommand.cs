using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Application.Common;
using Microsoft.EntityFrameworkCore;
namespace EnterpriseHub.Application.Features.Shipments.DeleteShipment
{
    public sealed record DeleteShipmentCommand(Guid Id);

    public sealed class DeleteShipmentHandler(IApplicationDbContext db)
    {
        public async Task<Result> Handle(DeleteShipmentCommand command, CancellationToken cancellationToken)
        {
            // Con seguimiento: vamos a modificar la entidad.
            // Los filtros Tenant y SoftDelete se aplican solos: si es de otra organización
            // o ya estaba borrado, aquí llega null y la respuesta es 404.
            var shipment = await db.Shipments.FirstOrDefaultAsync(s => s.Id == command.Id, cancellationToken);

            if (shipment is null)
            {
                return ShipmentErrors.NotFound;
            }

            shipment.Delete();
            await db.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
