namespace TaskManager.Application.ProjectManagement.Projects;

public sealed record UpdateProjectRequest(
    string Name,
    string? Description
);