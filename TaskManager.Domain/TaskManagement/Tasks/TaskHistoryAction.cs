namespace TaskManager.Domain.TaskManagement.Tasks;

public enum TaskHistoryAction
{
    Created,
    StateChanged,
    Assigned,
    Unassigned,
    DueDateChanged,
    Updated,
    Deleted
}
