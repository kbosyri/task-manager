using TaskManager.Application.Common.Abstractions;
using TaskManager.Application.ProjectManagement.Abstractions;
using TaskManager.Domain.ProjectManagement.Projects;

namespace TaskManager.Application.ProjectManagement.Projects;

public sealed class CreateProjectUseCase
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProjectUseCase(
        IProjectRepository projectRepository,
        IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid ownerId,
        CreateProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        var project = new Project(
            ownerId,
            request.Name,
            request.Description);

        _projectRepository.Add(project);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return project.Id;
    }
}