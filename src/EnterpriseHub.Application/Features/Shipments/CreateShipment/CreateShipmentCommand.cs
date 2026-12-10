using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Application.Abstractions.Identity;
using EnterpriseHub.Domain.Shipments;
using FluentValidation;

namespace EnterpriseHub.Application.Features.Shipments.CreateShipment
{
    public sealed record CreateShipmentCommand(string Description, string Origin, string Destination, DateTimeOffset ScheduledDeliveryAt);
    public sealed class CreateShipmentValidator : AbstractValidator<CreateShipmentCommand>
    {
        public CreateShipmentValidator(TimeProvider timeProvider)
        {
            RuleFor(x => x.Description).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Origin).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Destination).NotEmpty().MaximumLength(200);

            RuleFor(x => x.ScheduledDeliveryAt)
                .GreaterThan(_ => timeProvider.GetUtcNow())
                .WithMessage("La fecha de entrega debe estar en el futuro.");
        }
    }

    public sealed class CreateShipmentHandler(IApplicationDbContext db, ICurrentUser currentUser, TimeProvider timeProvider)
    {
        public async Task<Guid> Handle(CreateShipmentCommand command, CancellationToken cancellationToken)
        {
            var shipment = Shipment.Create(
                currentUser.OrganizationId,
                command.Description,
                command.Origin,
                command.Destination,
                command.ScheduledDeliveryAt,
                timeProvider.GetUtcNow());

            db.Shipments.Add(shipment);
            await db.SaveChangesAsync(cancellationToken);

            return shipment.Id;
        }
    }
}
