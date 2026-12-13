using EnterpriseHub.Domain.Organizations;
using EnterpriseHub.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseHub.Infrastructure.Configurations
{
    internal sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.HasOne<Organization>()
                .WithMany()
                .HasForeignKey(u => u.OrganizationId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
