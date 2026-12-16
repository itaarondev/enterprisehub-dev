using EnterpriseHub.Domain.Shipments;

namespace EnterpriseHub.UnitTests.Domain.Shipments
{
    public sealed class ShipmentTests
    {
        // Las 9 combinaciones posibles: solo dos son válidas.
        // TheoryData<T1, T2, T3> es una forma de xUnit de guardar filas de datos para una prueba parametrizada ([Theory]
        // Al ser static y con =>, se evalúa una vez y se reutiliza. xUnit lo lee gracias a [MemberData] (lo vemos abajo).
        public static TheoryData<ShipmentStatus, ShipmentStatus, bool> Transitions => new()
        {
            { ShipmentStatus.Pending, ShipmentStatus.Pending, false },
            { ShipmentStatus.Pending, ShipmentStatus.InTransit, true },
            { ShipmentStatus.Pending, ShipmentStatus.Delivered, false },
            { ShipmentStatus.InTransit, ShipmentStatus.Pending, false },
            { ShipmentStatus.InTransit, ShipmentStatus.InTransit, false },
            { ShipmentStatus.InTransit, ShipmentStatus.Delivered, true },
            { ShipmentStatus.Delivered, ShipmentStatus.Pending, false },
            { ShipmentStatus.Delivered, ShipmentStatus.InTransit, false },
            { ShipmentStatus.Delivered, ShipmentStatus.Delivered, false }
        };

        // Convención de nombres: Método_Escenario_Resultado
        // Así, con solo leer el nombre sabes qué falla si la prueba se rompe

        
        // Verifica que empieza en Pending, que no está borrado y que no tiene tareas.
        [Fact]
        public void Create_NewShipment_StartsPendingAndNotDeleted()
        {
            // Arrange
            var shipment = TestShipments.Create();

            // Act            
            Assert.Equal(ShipmentStatus.Pending, shipment.Status);
            Assert.False(shipment.IsDeleted);
            Assert.Empty(shipment.Tasks);
        }


        // Prueba la regla de transición sin modificar el envío: solo pregunta "¿puedo avanzar a X?" y comprueba si la respuesta coincide con lo esperado en las 9 combinaciones.
        [Theory] // indica que el método se ejecutará varias veces, una por cada fila de datos
        [MemberData(nameof(Transitions))] // le dice de dónde sacar los datos: la propiedad Transitions que definimos arriba.
        public void CanAdvanceTo_AnyCombination_ReturnsExpected(ShipmentStatus current, ShipmentStatus next, bool expected)
        {
            // Arrange
            var shipment = TestShipments.InStatus(current);

            // Act  
            var canAdvance = shipment.CanAdvanceTo(next);

            // Assert
            Assert.Equal(expected, canAdvance);
        }


        // Prueba que avanzar de Pending a InTransit sí cambia el estado.
        [Fact]
        public void AdvanceTo_ValidTransition_ChangesStatus()
        {
            // Arrange
            var shipment = TestShipments.Create();

            // Act
            shipment.AdvanceTo(ShipmentStatus.InTransit);

            // Assert
            Assert.Equal(ShipmentStatus.InTransit, shipment.Status);
        }


        // Intenta pasar directamente de Pending a Delivered (transición inválida).
        [Fact]
        public void AdvanceTo_InvalidTransition_ThrowsAndKeepsStatus()
        {
            var shipment = TestShipments.Create();

            // comprueba que se lanza exactamente esa excepción
            Assert.Throws<InvalidOperationException>(() => shipment.AdvanceTo(ShipmentStatus.Delivered));
            // Después verifica que el estado no cambió: la operación falló y el objeto quedó intacto.
            Assert.Equal(ShipmentStatus.Pending, shipment.Status);
        }

        // Prueba que Delete() pone IsDeleted en true.
        [Fact]
        public void Delete_ExistingShipment_MarksAsDeleted()
        {
            var shipment = TestShipments.Create();

            shipment.Delete();

            Assert.True(shipment.IsDeleted);
        }

        // Prueba que al añadir una tarea
        [Fact]
        public void AddTask_NewTask_IsAddedAsPending()
        {
            var shipment = TestShipments.Create();

            var task = shipment.AddTask("Recoger mercancía", TestShipments.Now);

            // la lista Tasks tiene exactamente una tarea (Assert.Single)
            Assert.Single(shipment.Tasks);
            // la tarea nueva empieza en Pending.
            Assert.Equal(ShipmentTaskStatus.Pending, task.Status);
        }
    }
}
