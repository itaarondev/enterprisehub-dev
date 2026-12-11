using EnterpriseHub.Domain.Shipments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseHub.Infrastructure.Configurations
{
    internal sealed class ShipmentTaskConfiguration : IEntityTypeConfiguration<ShipmentTask>
    {
        public void Configure(EntityTypeBuilder<ShipmentTask> builder)
        {
            builder.ToTable("ShipmentTasks");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Description).IsRequired().HasMaxLength(200);

            builder.Property(t => t.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(t => t.CreatedAt);
        }
    }
}
