using EnterpriseHub.Api.Common;
using EnterpriseHub.Application.Features.Shipments.UpdateShipmentStatus;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EnterpriseHub.Api.Features.Shipments.UpdateShipmentStatus
{
    public static class UpdateShipmentStatusEndpoint
    {
        public static RouteGroupBuilder MapUpdateShipmentStatus(this RouteGroupBuilder group)
        {
            group.MapPatch("/{id:guid}/status", HandleAsync)
                .AddEndpointFilter<ValidationFilter<UpdateShipmentStatusCommand>>()
                .ProducesValidationProblem();

            return group;
        }

        // id: viene de la ruta. command: viene del cuerpo JSON.
        // Results<NoContent, ProblemHttpResult>: las dos únicas respuestas posibles (204 o error).
        private static async Task<Results<NoContent, ProblemHttpResult>> HandleAsync(Guid id, UpdateShipmentStatusCommand command, UpdateShipmentStatusHandler handler, CancellationToken cancellationToken)
        {
            var result = await handler.Handle(id, command, cancellationToken);

            if (result.IsFailure)
            {
                return result.Error.ToProblem();
            }

            return TypedResults.NoContent();
        }
    }
}
