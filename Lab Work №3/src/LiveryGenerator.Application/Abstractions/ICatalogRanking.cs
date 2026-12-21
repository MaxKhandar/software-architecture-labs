using LiveryGenerator.Domain.Projects;

namespace LiveryGenerator.Application.Abstractions;

/// <summary>Положение работы в рейтинге каталога (FR-12).</summary>
public interface ICatalogRanking
{
    /// <summary>Сколько работ каталога стоит выше указанной. 0 — работа на первом месте.</summary>
    Task<int> CountRankedAboveAsync(Project work, CancellationToken ct);
}
