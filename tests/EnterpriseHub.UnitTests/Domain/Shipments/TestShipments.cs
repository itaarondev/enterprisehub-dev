using EnterpriseHub.Domain.Shipments;

namespace EnterpriseHub.UnitTests.Domain.Shipments
{
    // el helper de datos
    // internal static: solo visible dentro del proyecto de pruebas.
    internal static class TestShipments
    {
        // Datos de prueba reutilizables. Una fecha fija hace que las pruebas sean deterministas.
        public static readonly DateTimeOffset Now = new(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);

        public static Shipment Create() => Shipment.Create(
            Guid.NewGuid(),
            "Lavadoras",
            "Planta Monterrey",
            "CEDIS Toluca",
            Now.AddDays(1),
            Now);

        // Lleva el envío al estado pedido usando solo transiciones válidas del dominio.
        // Devuelve un envío en el estado que pidas.
        public static Shipment InStatus(ShipmentStatus status)
        {
            var shipment = Create();

            switch (status)
            {
                case ShipmentStatus.InTransit:
                    shipment.AdvanceTo(ShipmentStatus.InTransit);
                    break;
                case ShipmentStatus.Delivered:
                    shipment.AdvanceTo(ShipmentStatus.InTransit);
                    shipment.AdvanceTo(ShipmentStatus.Delivered);
                    break;
            }

            return shipment;
        }
    }
}
