using EnterpriseHub.Application.Abstractions.Data;
using EnterpriseHub.Application.Common;
using EnterpriseHub.Domain.Shipments;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHub.Application.Features.Shipments.GetShipments
{
    public sealed record GetShipmentsQuery(ShipmentStatus? Status = null, int Page = 1, int PageSize = 20);

    public sealed record ShipmentSummaryResponse(
    Guid Id,
    string Description,
    string Destination,
    DateTimeOffset ScheduledDeliveryAt,
    ShipmentStatus Status,
    DateTimeOffset CreatedAt);

    public sealed class GetShipmentsQueryValidator : AbstractValidator<GetShipmentsQuery>
    {
        public const int MaxPage = 100_000;
        public const int MaxPageSize = 50;

        public GetShipmentsQueryValidator()
        {
            RuleFor(q => q.Status)
                .IsInEnum()
                .When(q => q.Status.HasValue);

            RuleFor(q => q.Page)
                .InclusiveBetween(1, MaxPage);

            RuleFor(q => q.PageSize)
                .InclusiveBetween(1, MaxPageSize);
        }
    }

    public sealed class GetShipmentsHandler(IApplicationDbContext db)
    {
        public async Task<PagedResponse<ShipmentSummaryResponse>> HandleAsync(
            GetShipmentsQuery query,
            CancellationToken ct)
        {
            var shipments = db.Shipments.AsNoTracking();

            if (query.Status is { } status)
            {
                shipments = shipments.Where(s => s.Status == status);
            }

            var totalCount = await shipments.CountAsync(ct);

            var items = await shipments
                .OrderByDescending(s => s.CreatedAt)
                .ThenByDescending(s => s.Id)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(s => new ShipmentSummaryResponse(
                    s.Id,
                    s.Description,
                    s.Destination,
                    s.ScheduledDeliveryAt,
                    s.Status,
                    s.CreatedAt))
                .ToListAsync(ct);

            return new PagedResponse<ShipmentSummaryResponse>(items, query.Page, query.PageSize, totalCount);
        }
    }
}
