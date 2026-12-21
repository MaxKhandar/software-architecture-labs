using LiveryGenerator.Application.Abstractions;
using LiveryGenerator.Domain.Catalog;
using LiveryGenerator.Domain.Projects;
using LiveryGenerator.Domain.Ratings;

namespace LiveryGenerator.Infrastructure.InMemory;

// Реализации тех же интерфейсов, что и в Persistence, но поверх списков в памяти.
// Нужны, чтобы запустить сценарий без PostgreSQL и RabbitMQ.

internal sealed class InMemoryProjectRepository(InMemoryStore store) : IProjectRepository
{
    public Task<Project?> GetByIdAsync(Guid projectId, CancellationToken ct)
    {
        lock (store.Sync)
            return Task.FromResult(store.Projects.FirstOrDefault(p => p.Id == projectId));
    }
}

/// <summary>Оценки копятся до SaveChangesAsync, как в EF Core.</summary>
internal sealed class InMemoryUnitOfWork(InMemoryStore store) : IUnitOfWork
{
    internal List<Rating> PendingRatings { get; } = [];

    public Task SaveChangesAsync(CancellationToken ct)
    {
        lock (store.Sync)
        {
            store.Ratings.AddRange(PendingRatings);
            PendingRatings.Clear();
        }
        return Task.CompletedTask;
    }
}

internal sealed class InMemoryRatingRepository(InMemoryStore store, InMemoryUnitOfWork unitOfWork) : IRatingRepository
{
    public Task<bool> ExistsAsync(Guid projectId, Guid userId, CancellationToken ct)
    {
        lock (store.Sync)
            return Task.FromResult(store.Ratings.Any(r => r.ProjectId == projectId && r.UserId == userId));
    }

    public void Add(Rating rating) => unitOfWork.PendingRatings.Add(rating);
}

internal sealed class InMemoryUserRepository(InMemoryStore store) : IUserRepository
{
    public Task<string> GetEmailAsync(Guid userId, CancellationToken ct)
    {
        lock (store.Sync)
            return Task.FromResult(store.Users.Single(u => u.Id == userId).Email);
    }
}

internal sealed class InMemoryCatalogRanking(InMemoryStore store) : ICatalogRanking
{
    // То же правило, что в EfCatalogRanking, только выражение компилируется в обычную функцию.
    public Task<int> CountRankedAboveAsync(Project work, CancellationToken ct)
    {
        var rankedAbove = CatalogRanking.RankedAbove(work).Compile();
        lock (store.Sync)
            return Task.FromResult(store.Projects.Count(rankedAbove));
    }
}
