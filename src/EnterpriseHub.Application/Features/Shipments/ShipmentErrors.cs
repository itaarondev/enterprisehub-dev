using EnterpriseHub.Application.Common;

namespace EnterpriseHub.Application.Features.Shipments
{
    public static class ShipmentErrors
    {
        public static readonly Error NotFound = Error.NotFound(
            "Shipments.NotFound",
            "El envío solicitado no existe.");
    }
}
