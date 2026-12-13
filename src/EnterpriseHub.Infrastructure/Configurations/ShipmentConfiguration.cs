using EnterpriseHub.Domain.Organizations;
using EnterpriseHub.Domain.Shipments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseHub.Infrastructure.Configurations
{
    internal sealed class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
    {
        public void Configure(EntityTypeBuilder<Shipment> builder)
        {
            builder.ToTable("Shipments");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Description).HasMaxLength(200).IsRequired();
            builder.Property(s => s.Origin).HasMaxLength(200).IsRequired();
            builder.Property(s => s.Destination).HasMaxLength(200).IsRequired();

            builder.Property(s => s.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            // relación de uno a muchos (1:N)
            builder.HasMany(s => s.Tasks) // Un Shipment tiene muchas Tasks
                .WithOne() // Cada Task pertenece a un solo Shipment, pero no necesito una propiedad de navegación de vuelta  (sin navegación inversa)
                .HasForeignKey(t => t.ShipmentId) // La clave foránea que las une es ShipmentId
                .IsRequired() // Esta relación es obligatoria
                .OnDelete(DeleteBehavior.Cascade); // Y si se borra un Shipment, se deben borrar en cascada todas sus Tasks

            // relación de uno a uno (1:1) o muchos a 1 (N:1)
            builder.HasOne<Organization>()
                .WithMany() // Significa que una Organization puede tener muchos Shipment
                .HasForeignKey(s => s.OrganizationId) // La clave foránea que las une es OrganizationId
                .IsRequired() // Esta relación es obligatoria
                .OnDelete(DeleteBehavior.Restrict); // No permitas que se elimine la Organización si tiene Envíos asociados. Restrict te protege de desastres accidentales.

            builder.HasIndex(s => new { s.OrganizationId, s.CreatedAt });
        }
    }
}
