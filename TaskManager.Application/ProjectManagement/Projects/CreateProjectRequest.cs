namespace TaskManager.Application.ProjectManagement.Projects;

public sealed record CreateProjectRequest(
    string Name,
    string? Description);