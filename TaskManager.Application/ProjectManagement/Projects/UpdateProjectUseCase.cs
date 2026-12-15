using TaskManager.Application.Common.Abstractions;
using TaskManager.Application.ProjectManagement.Abstractions;

namespace TaskManager.Application.ProjectManagement.Projects;

public sealed class UpdateProjectUseCase
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProjectUseCase(
        IProjectRepository projectRepository,
        IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> ExecuteAsync(
        Guid projectId,
        Guid userId,
        UpdateProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(
            projectId,
            cancellationToken);

        if (project is null ||
            project.IsDeleted ||
            !project.IsOwner(userId))
        {
            return false;
        }

        project.UpdateDetails(
            userId,
            request.Name,
            request.Description);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}