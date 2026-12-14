using LiveryGenerator.Domain.Ratings;

namespace LiveryGenerator.Application.Abstractions;

public interface IRatingRepository
{
    Task<bool> ExistsAsync(Guid projectId, Guid userId, CancellationToken ct);

    /// <summary>Добавляет оценку к текущей единице работы. В базу она попадёт при SaveChangesAsync.</summary>
    void Add(Rating rating);
}
