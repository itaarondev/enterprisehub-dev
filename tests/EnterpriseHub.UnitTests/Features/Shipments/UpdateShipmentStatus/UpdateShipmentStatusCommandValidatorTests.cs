using EnterpriseHub.Application.Features.Shipments.UpdateShipmentStatus;
using EnterpriseHub.Domain.Shipments;
using FluentValidation.TestHelper;

namespace EnterpriseHub.UnitTests.Features.Shipments.UpdateShipmentStatus
{
    public sealed class UpdateShipmentStatusCommandValidatorTests
    {
        private readonly UpdateShipmentStatusCommandValidator _validator = new();

        // El validador solo comprueba que el valor exista; si la transición es válida lo decide el dominio (409).
        [Theory]
        [InlineData(ShipmentStatus.Pending)]
        [InlineData(ShipmentStatus.InTransit)]
        [InlineData(ShipmentStatus.Delivered)]
        public void Validate_DefinedStatus_HasNoErrors(ShipmentStatus status)
        {
            var result = _validator.TestValidate(new UpdateShipmentStatusCommand(status));

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_UndefinedStatus_HasError()
        {
            var result = _validator.TestValidate(new UpdateShipmentStatusCommand((ShipmentStatus)99));

            result.ShouldHaveValidationErrorFor(c => c.Status);
        }
    }
}
