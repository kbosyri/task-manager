
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DomainTask = TaskManager.Domain.TaskManagement.Tasks.Task;
using TaskManager.Domain.ProjectManagement.Projects;
using TaskManager.Domain.TaskManagement.Tasks;
using TaskManager.Infrastructure.identity;

namespace TaskManager.Infrastructure.Persistence.Configurations;

public class TaskConfiguration : IEntityTypeConfiguration<DomainTask>
{
    public void Configure(EntityTypeBuilder<DomainTask> builder)
    {
        builder.ToTable("Tasks");

        builder.HasKey(task => task.Id);

        builder.Property(task => task.ProjectId)
            .IsRequired();

        builder.Property(task => task.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(task => task.Description)
            .HasMaxLength(2000);

        builder.Property(task => task.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(task => task.Priority)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(task => task.CreatedBy)
            .IsRequired();

        builder.Property(task => task.AssignedUserId);

        builder.Property(task => task.DueDate);

        builder.Property(task => task.CreatedAt)
            .IsRequired();

        builder.Property(task => task.UpdatedAt)
            .IsRequired();

        builder.Property(task => task.DeletedAt);

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(task => task.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(task => task.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(task => task.AssignedUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany<TaskHistoryEntry>(task => task.History)
            .WithOne()
            .HasForeignKey(entry => entry.TaskId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(task => task.History)
            .HasField("_history")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
