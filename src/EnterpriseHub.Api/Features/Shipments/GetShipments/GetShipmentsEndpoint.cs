using EnterpriseHub.Api.Common;
using EnterpriseHub.Application.Features.Shipments.GetShipments;

namespace EnterpriseHub.Api.Features.Shipments.GetShipments
{
    public static class GetShipmentsEndpoint
    {
        public static RouteGroupBuilder MapGetShipments(this RouteGroupBuilder group)
        {
            group.MapGet("/", async ([AsParameters] GetShipmentsQuery query, GetShipmentsHandler handler, CancellationToken ct) =>
                    TypedResults.Ok(await handler.HandleAsync(query, ct)) )
                .AddEndpointFilter<ValidationFilter<GetShipmentsQuery>>()
                .ProducesValidationProblem();

            return group;
        }
    }
}
