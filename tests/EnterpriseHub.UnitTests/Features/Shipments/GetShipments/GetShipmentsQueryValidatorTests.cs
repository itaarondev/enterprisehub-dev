using EnterpriseHub.Application.Features.Shipments.GetShipments;
using EnterpriseHub.Domain.Shipments;
using FluentValidation.TestHelper;

namespace EnterpriseHub.UnitTests.Features.Shipments.GetShipments
{
    public sealed class GetShipmentsQueryValidatorTests
    {
        private readonly GetShipmentsQueryValidator _validator = new();

        [Fact]
        public void Validate_DefaultQuery_HasNoErrors()
        {
            var result = _validator.TestValidate(new GetShipmentsQuery());

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(GetShipmentsQueryValidator.MaxPage + 1)]
        public void Validate_PageOutOfRange_HasError(int page)
        {
            var result = _validator.TestValidate(new GetShipmentsQuery(Page: page));

            result.ShouldHaveValidationErrorFor(q => q.Page);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(GetShipmentsQueryValidator.MaxPage)]
        public void Validate_PageAtLimits_HasNoErrors(int page)
        {
            var result = _validator.TestValidate(new GetShipmentsQuery(Page: page));

            result.ShouldNotHaveValidationErrorFor(q => q.Page);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(GetShipmentsQueryValidator.MaxPageSize + 1)]
        public void Validate_PageSizeOutOfRange_HasError(int pageSize)
        {
            var result = _validator.TestValidate(new GetShipmentsQuery(PageSize: pageSize));

            result.ShouldHaveValidationErrorFor(q => q.PageSize);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(GetShipmentsQueryValidator.MaxPageSize)]
        public void Validate_PageSizeAtLimits_HasNoErrors(int pageSize)
        {
            var result = _validator.TestValidate(new GetShipmentsQuery(PageSize: pageSize));

            result.ShouldNotHaveValidationErrorFor(q => q.PageSize);
        }

        [Fact]
        public void Validate_UndefinedStatus_HasError()
        {
            var result = _validator.TestValidate(new GetShipmentsQuery(Status: (ShipmentStatus)99));

            result.ShouldHaveValidationErrorFor(q => q.Status);
        }
    }
}
