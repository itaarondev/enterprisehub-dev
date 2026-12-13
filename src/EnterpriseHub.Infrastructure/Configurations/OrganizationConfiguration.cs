using EnterpriseHub.Domain.Organizations;
using EnterpriseHub.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseHub.Infrastructure.Configurations
{
    internal sealed class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
    {
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.ToTable("Organizations");

            builder.HasKey(o => o.Id);

            builder.Property(o => o.Name).HasMaxLength(200).IsRequired();

            builder.HasIndex(o => o.Name).IsUnique();

            builder.HasData(
                new { Id = SeedOrganizations.NorthwindRetailId, Name = "Northwind Retail" },
                new { Id = SeedOrganizations.ContosoHomeId, Name = "Contoso Home" });
        }
    }
}
