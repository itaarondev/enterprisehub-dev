using EnterpriseHub.Application.Features.Shipments.CreateShipmentTask;
using FluentValidation.TestHelper;

namespace EnterpriseHub.UnitTests.Features.Shipments.CreateShipmentTask
{
    public sealed class CreateShipmentTaskCommandValidatorTests
    {
        private readonly CreateShipmentTaskCommandValidator _validator = new();

        [Fact]
        public void Validate_DescriptionOf200_HasNoErrors()
        {
            var result = _validator.TestValidate(new CreateShipmentTaskCommand(new string('a', 200)));

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Validate_EmptyDescription_HasError(string description)
        {
            var result = _validator.TestValidate(new CreateShipmentTaskCommand(description));

            result.ShouldHaveValidationErrorFor(c => c.Description);
        }

        [Fact]
        public void Validate_DescriptionLongerThan200_HasError()
        {
            var result = _validator.TestValidate(new CreateShipmentTaskCommand(new string('a', 201)));

            result.ShouldHaveValidationErrorFor(c => c.Description);
        }
    }
}
