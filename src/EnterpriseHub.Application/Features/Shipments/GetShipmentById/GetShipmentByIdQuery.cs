using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Application.Abstractions.Identity;
using EnterpriseHub.Application.Common;
using EnterpriseHub.Domain.Shipments;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHub.Application.Features.Shipments.GetShipmentById
{
    public sealed record GetShipmentByIdQuery(Guid Id);

    // El DTO no incluye OrganizationId ni IsDeleted. El cliente no necesita ver el tenant ni los detalles internos.
    public sealed record ShipmentDetailsResponse(
    Guid Id,
    string Description,
    string Origin,
    string Destination,
    DateTimeOffset ScheduledDeliveryAt,
    ShipmentStatus Status,
    DateTimeOffset CreatedAt);

    public sealed class GetShipmentByIdHandler(IApplicationDbContext db, ICurrentUser currentUser)
    {
        public async Task<Result<ShipmentDetailsResponse>> Handle(
            GetShipmentByIdQuery query,
            CancellationToken cancellationToken)
        {
            var organizationId = currentUser.OrganizationId;

            var shipment = await db.Shipments
                .AsNoTracking() // es una lectura, así que EF Core no necesita registrar la entidad en el change tracker. Ahorra memoria y tiempo.
                .Where(s => s.Id == query.Id && s.OrganizationId == organizationId)
                .Select(s => new ShipmentDetailsResponse(
                    s.Id,
                    s.Description,
                    s.Origin,
                    s.Destination,
                    s.ScheduledDeliveryAt,
                    s.Status,
                    s.CreatedAt))
                .FirstOrDefaultAsync(cancellationToken);

            // Select directo al DTO: EF Core genera un SELECT solo con las siete columnas que usa el DTO, no con toda la fila.
            // Es la razón por la que no necesitamos repositorios: una proyección a la medida de cada caso de uso es más eficiente
            // que un GetById genérico que devuelve la entidad completa.

            if (shipment is null)
            {
                return ShipmentErrors.NotFound;
            }

            return shipment;
        }
    }

}
