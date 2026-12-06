using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManager.Domain.ProjectManagement.Projects;

namespace TaskManager.Infrastructure.Persistence.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");

        builder.HasKey(project => project.Id);

        builder.Property(project => project.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(project => project.Description)
            .HasMaxLength(2000);

        builder.Property(project => project.OwnerId)
            .IsRequired();

        builder.Property(project => project.CreatedAt)
            .IsRequired();

        builder.Property(project => project.UpdatedAt)
            .IsRequired();

        builder.Property(project => project.DeletedAt);

        builder.Ignore(project => project.DomainEvents);

        builder.OwnsMany(project => project.Memberships, membership =>
        {
            membership.ToTable("ProjectMemberships");
        
            membership.WithOwner()
                .HasForeignKey("ProjectId");
        
            membership.HasKey("ProjectId", "UserId");
        
            membership.Property(m => m.UserId)
                .IsRequired();
        
            membership.Property(m => m.IsAdministrator)
                .IsRequired();
        
            membership.Property(m => m.JoinedAt)
                .IsRequired();
        });

        builder.Navigation(project => project.Memberships)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
