using EnterpriseHub.Domain.Shipments;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseHub.Application.Abstractions.Data
{
    public interface IApplicationDbContext
    {
        DbSet<Shipment> Shipments { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
