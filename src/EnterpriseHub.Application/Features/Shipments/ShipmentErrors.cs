using EnterpriseHub.Application.Common;
using EnterpriseHub.Domain.Shipments;

namespace EnterpriseHub.Application.Features.Shipments
{
    public static class ShipmentErrors
    {
        public static readonly Error NotFound = Error.NotFound(
            "Shipments.NotFound",
            "El envío solicitado no existe.");

        public static readonly Error TaskNotFound = Error.NotFound(
            "Shipments.TaskNotFound",
            "La tarea solicitada no existe.");

        public static readonly Error TaskAlreadyCompleted = Error.Conflict(
            "Shipments.TaskAlreadyCompleted",
            "La tarea ya está completada.");

        public static Error InvalidStatusTransition(ShipmentStatus from, ShipmentStatus to) =>
            Error.Conflict(
                "Shipments.InvalidStatusTransition",
                $"No se puede pasar de {from} a {to}.");
    }
}
