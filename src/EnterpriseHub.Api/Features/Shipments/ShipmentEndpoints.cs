using EnterpriseHub.Api.Features.Shipments.CompleteShipmentTask;
using EnterpriseHub.Api.Features.Shipments.CreateShipment;
using EnterpriseHub.Api.Features.Shipments.CreateShipmentTask;
using EnterpriseHub.Api.Features.Shipments.DeleteShipment;
using EnterpriseHub.Api.Features.Shipments.GetShipmentById;
using EnterpriseHub.Api.Features.Shipments.GetShipments;
using EnterpriseHub.Api.Features.Shipments.UpdateShipmentStatus;

namespace EnterpriseHub.Api.Features.Shipments
{
    // Agrupador de Endpoints para todo lo relacionado con Envíos (Shipments).
    public static class ShipmentEndpoints
    {
        // este archivo es el director de orquesta 
        // this IEndpointRouteBuilder app: Es un método de extensión para la interfaz que maneja las rutas en ASP.NET Core
        public static IEndpointRouteBuilder MapShipmentEndpoints(this IEndpointRouteBuilder app)
        {
            // Para mantener el archivo Program.cs (el punto de entrada de tu API) lo más limpio posible.
            // En lugar de tener 50 líneas de app.MapPost, app.MapGet, etc., solo tendrás una línea: app.MapShipmentEndpoints();

            // La creación del Grupo de Rutas
            // .WithTags("Shipments"): Esto es puramente para la documentación. OpenAPI, agrupará todos estos endpoints bajo una etiqueta llamada "Shipments"
            var group = app.MapGroup("/shipments").WithTags("Shipments").RequireAuthorization();

            group.MapCreateShipment();
            group.MapGetShipmentById();
            group.MapGetShipments();
            group.MapUpdateShipmentStatus();
            group.MapDeleteShipment();
            group.MapCreateShipmentTask();
            group.MapCompleteShipmentTask();

            return app;
        }
    }
}
