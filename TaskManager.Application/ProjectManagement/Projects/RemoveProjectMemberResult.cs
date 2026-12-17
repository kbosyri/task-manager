namespace TaskManager.Application.ProjectManagement.Projects;

public enum RemoveProjectMemberResult
{
    Removed,
    ProjectNotFound,
    Forbidden,
    MemberNotFound,
    CannotRemoveOwner,
    CannotRemoveAdministrator
}