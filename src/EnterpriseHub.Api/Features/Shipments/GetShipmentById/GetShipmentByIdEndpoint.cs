using EnterpriseHub.Api.Common;
using EnterpriseHub.Application.Features.Shipments.GetShipmentById;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EnterpriseHub.Api.Features.Shipments.GetShipmentById
{
    public static class GetShipmentByIdEndpoint
    {
        public static RouteGroupBuilder MapGetShipmentById(this RouteGroupBuilder group)
        {
            //  {id:guid}: si alguien llama a /api/shipments/abc, la ruta ni siquiera coincide y la respuesta es 404, no 400
            group.MapGet("/{id:guid}", HandleAsync)
                .ProducesValidationProblem();

            return group;
        }

        // Results<Ok<...>, ProblemHttpResult> declara las dos únicas respuestas posibles. El compilador impide devolver otra cosa por accidente, y OpenAPI las documenta.
        private static async Task<Results<Ok<ShipmentDetailsResponse>, ProblemHttpResult>> HandleAsync(Guid id, GetShipmentByIdHandler handler, CancellationToken cancellationToken)
        {
            var result = await handler.Handle(new GetShipmentByIdQuery(id), cancellationToken);

            if (result.IsFailure)
            {
                return result.Error.ToProblem();
            }

            return TypedResults.Ok(result.Value);
        }
    }
}
