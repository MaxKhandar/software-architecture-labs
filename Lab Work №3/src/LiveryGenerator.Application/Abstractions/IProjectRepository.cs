using LiveryGenerator.Domain.Projects;

namespace LiveryGenerator.Application.Abstractions;

/// <summary>Загрузка проекта по идентификатору. Изменения сохраняет <see cref="IUnitOfWork"/>.</summary>
public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid projectId, CancellationToken ct);
}
