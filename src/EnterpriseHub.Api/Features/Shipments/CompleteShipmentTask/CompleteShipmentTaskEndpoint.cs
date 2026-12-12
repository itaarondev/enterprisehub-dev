using EnterpriseHub.Api.Common;
using EnterpriseHub.Application.Features.Shipments.CompleteShipmentTask;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EnterpriseHub.Api.Features.Shipments.CompleteShipmentTask
{
    public static class CompleteShipmentTaskEndpoint
    {
        public static RouteGroupBuilder MapCompleteShipmentTask(this RouteGroupBuilder group)
        {
            group.MapPost("/{id:guid}/tasks/{taskId:guid}/complete", HandleAsync);

            return group;
        }

        private static async Task<Results<NoContent, ProblemHttpResult>> HandleAsync(Guid id, Guid taskId, CompleteShipmentTaskHandler handler, CancellationToken cancellationToken)
        {
            var result = await handler.Handle(new CompleteShipmentTaskCommand(id, taskId), cancellationToken);

            if (result.IsFailure)
            {
                return result.Error.ToProblem();
            }

            return TypedResults.NoContent();
        }
    }
}
