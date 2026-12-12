using EnterpriseHub.Api.Common;
using EnterpriseHub.Application.Features.Shipments.DeleteShipment;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EnterpriseHub.Api.Features.Shipments.DeleteShipment
{
    public static class DeleteShipmentEndpoint
    {
        public static RouteGroupBuilder MapDeleteShipment(this RouteGroupBuilder group)
        {
            group.MapDelete("/{id:guid}", HandleAsync);

            return group;
        }

        private static async Task<Results<NoContent, ProblemHttpResult>> HandleAsync(Guid id, DeleteShipmentHandler handler, CancellationToken cancellationToken)
        {
            var result = await handler.Handle(new DeleteShipmentCommand(id), cancellationToken);

            if (result.IsFailure)
            {
                return result.Error.ToProblem();
            }

            return TypedResults.NoContent();
        }
    }
}
