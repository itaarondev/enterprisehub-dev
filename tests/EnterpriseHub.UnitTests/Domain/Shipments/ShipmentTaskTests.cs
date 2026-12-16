using EnterpriseHub.Domain.Shipments;

namespace EnterpriseHub.UnitTests.Domain.Shipments
{
    public sealed class ShipmentTaskTests
    {
        // ShipmentTask.Create es internal: la tarea se obtiene a través de su agregado, como en producción.
        private static ShipmentTask CreateTask() =>
            TestShipments.Create().AddTask("Entregar en CEDIS", TestShipments.Now);

        [Fact]
        public void CanComplete_PendingTask_ReturnsTrue()
        {
            var task = CreateTask();

            Assert.True(task.CanComplete());
        }

        [Fact]
        public void Complete_PendingTask_MarksAsCompleted()
        {
            var task = CreateTask();

            task.Complete();

            Assert.Equal(ShipmentTaskStatus.Completed, task.Status);
            Assert.False(task.CanComplete());
        }

        [Fact]
        public void Complete_AlreadyCompleted_Throws()
        {
            var task = CreateTask();
            task.Complete();

            Assert.Throws<InvalidOperationException>(task.Complete);
        }
    }
}
