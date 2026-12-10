
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManager.Domain.TaskManagement.Tasks;
using TaskManager.Infrastructure.identity;
using DomainTask = TaskManager.Domain.TaskManagement.Tasks.Task;

namespace TaskManager.Infrastructure.Persistence.Configurations;

public class TaskHistoryEntryConfiguration
    : IEntityTypeConfiguration<TaskHistoryEntry>
{
    public void Configure(EntityTypeBuilder<TaskHistoryEntry> builder)
    {
        builder.ToTable("TaskHistoryEntries");

        builder.HasKey(entry => entry.Id);

        builder.Property(entry => entry.TaskId)
            .IsRequired();

        builder.Property(entry => entry.Action)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(entry => entry.CreatedAt)
            .IsRequired();

        builder.Property(entry => entry.CreatedBy)
            .IsRequired();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(entry => entry.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
