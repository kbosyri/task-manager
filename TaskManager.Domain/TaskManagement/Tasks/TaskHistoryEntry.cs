namespace TaskManager.Domain.TaskManagement.Tasks;

public sealed class TaskHistoryEntry
{
    public Guid Id { get; private set; }

    public Guid TaskId { get; private set; }

    public TaskHistoryAction Action { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public Guid CreatedBy { get; private set; }

    private TaskHistoryEntry()
    {
    }

    internal TaskHistoryEntry(Guid taskId, TaskHistoryAction action, Guid createdBy, DateTime? createdAt = null)
    {
        Id = Guid.NewGuid();
        TaskId = taskId;
        Action = action;
        CreatedAt = createdAt ?? DateTime.UtcNow;
        CreatedBy = createdBy;
    }
}
