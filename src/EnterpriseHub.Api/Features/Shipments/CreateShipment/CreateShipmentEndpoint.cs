using EnterpriseHub.Api.Common;
using EnterpriseHub.Application.Features.Shipments.CreateShipment;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EnterpriseHub.Api.Features.Shipments.CreateShipment
{
    // devolveremos el id. no debemos exponer las entidades de dominio al exterior
    public sealed record CreateShipmentResponse(Guid Id);

    public static class CreateShipmentEndpoint
    {
        //  Método de Extensión MapCreateShipment
        //  this RouteGroupBuilder group: Significa que este método se "engancha" a un grupo de rutas
        public static RouteGroupBuilder MapCreateShipment(this RouteGroupBuilder group)
        {
            // Define que este endpoint responde a peticiones POST en la ruta base del grupo 
            group.MapPost("/", HandleAsync)
                // Aquí es donde conectas el filtro
                // Le dice a la API: "Antes de ejecutar HandleAsync, haz pasar la petición por el ValidationFilter
                .AddEndpointFilter<ValidationFilter<CreateShipmentCommand>>()
                .ProducesValidationProblem();

            return group;
        }

        // command: ASP.NET Core asume que esto viene en el cuerpo (Body) de la petición HTTP en formato JSON. Lo deserializa automáticamente.
        // handler: Lo obtiene del contenedor de DI (recuerda que lo registramos con AddScoped en el DependencyInjection.cs)
        // cancellationToken: Como vimos antes, ASP.NET Core lo inyecta mágicamente para que puedas cancelar la operación si el cliente se desconecta.
        private static async Task<Created<CreateShipmentResponse>> HandleAsync(CreateShipmentCommand command, CreateShipmentHandler handler, CancellationToken cancellationToken)
        {
            // delega el trabajo al Handler
            var id = await handler.Handle(command, cancellationToken);

            // Devuelve un código HTTP 201 (Created). Es el estándar REST correcto cuando creas un recurso nuevo.
            // La cabecera Location de la respuesta HTTP. Le dice al cliente: "Oye, creé el recurso, y puedes encontrarlo en esta URL"
            // El cuerpo de la respuesta (el JSON que recibe el cliente)
            return TypedResults.Created($"/api/shipments/{id}", new CreateShipmentResponse(id));
        }
    }
}

/*
 Este archivo es el punto de entrada REST. Utiliza Minimal APIs y está organizado bajo Vertical Slice, agrupando la ruta, el filtro y el DTO de respuesta en una sola carpeta. 
 ASP.NET Core inyecta automáticamente el Command desde el body, el Handler desde el contenedor de DI y el CancellationToken de ASP.NET Core . 
El endpoint solo orquesta, delega la lógica al Handler y devuelve un HTTP 201 Created con el ID del nuevo envío, manteniendo la capa de API delgada y enfocada solo en el protocolo HTTP."
 */