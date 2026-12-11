using EnterpriseHub.Application.Abstractions.Data;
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
    DateTimeOffset CreatedAt,
    IReadOnlyList<ShipmentTaskResponse> Tasks);

    public sealed record ShipmentTaskResponse(
    Guid Id,
    string Description,
    ShipmentTaskStatus Status,
    DateTimeOffset CreatedAt);


    public sealed class GetShipmentByIdHandler(IApplicationDbContext db)
    {
        public async Task<Result<ShipmentDetailsResponse>> Handle(
            GetShipmentByIdQuery query,
            CancellationToken cancellationToken)
        {

            var shipment = await db.Shipments
                .AsNoTracking() // es una lectura, así que EF Core no necesita registrar la entidad en el change tracker. Ahorra memoria y tiempo.
                .Where(s => s.Id == query.Id)
                .Select(s => new ShipmentDetailsResponse(
                    s.Id,
                    s.Description,
                    s.Origin,
                    s.Destination,
                    s.ScheduledDeliveryAt,
                    s.Status,
                    s.CreatedAt,
                    s.Tasks
                        .OrderBy(t => t.CreatedAt) // Ordena la colección de tareas de forma ascendente (de la más antigua a la más nueva)
                        .ThenBy(t => t.Id) // Es el "desempate". Si dos tareas tienen exactamente el mismo CreatedAt (se crearon en el mismo milisegundo), entonces usará el Id para decidir cuál va primero
                        .Select(t => new ShipmentTaskResponse(t.Id, t.Description, t.Status, t.CreatedAt))
                        .ToList()
                    ))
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

/*
 Select se usa para proyectar o transformar datos. 
 En lugar de devolver la entidad original de la base de datos (que tiene todos los campos), estás creando un objeto nuevo en el aire usando la palabra clave new.
 */