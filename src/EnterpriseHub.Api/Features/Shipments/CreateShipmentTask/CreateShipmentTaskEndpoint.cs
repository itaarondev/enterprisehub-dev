using EnterpriseHub.Api.Common;
using EnterpriseHub.Application.Features.Shipments.CreateShipmentTask;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EnterpriseHub.Api.Features.Shipments.CreateShipmentTask
{
    public sealed record CreateShipmentTaskResponse(Guid Id);

    public static class CreateShipmentTaskEndpoint
    {
        public static RouteGroupBuilder MapCreateShipmentTask(this RouteGroupBuilder group)
        {
            group.MapPost("/{id:guid}/tasks", HandleAsync)
                .AddEndpointFilter<ValidationFilter<CreateShipmentTaskCommand>>()
                .ProducesValidationProblem();

            return group;
        }

        private static async Task<Results<Created<CreateShipmentTaskResponse>, ProblemHttpResult>> HandleAsync(Guid id, CreateShipmentTaskCommand command, CreateShipmentTaskHandler handler, CancellationToken cancellationToken)
        {
            var result = await handler.Handle(id, command, cancellationToken);

            if (result.IsFailure)
            {
                return result.Error.ToProblem();
            }

            // No existe un GET de una tarea suelta: Location apunta al envío, donde la tarea se ve.
            return TypedResults.Created($"/api/shipments/{id}", new CreateShipmentTaskResponse(result.Value));
        }
    }
}
