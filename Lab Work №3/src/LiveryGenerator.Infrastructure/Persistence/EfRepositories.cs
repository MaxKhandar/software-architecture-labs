using LiveryGenerator.Application.Abstractions;
using LiveryGenerator.Domain.Catalog;
using LiveryGenerator.Domain.Projects;
using LiveryGenerator.Domain.Ratings;
using Microsoft.EntityFrameworkCore;

namespace LiveryGenerator.Infrastructure.Persistence;

// Компонент Repositories из диаграммы компонентов: реализации на EF Core + PostgreSQL.

internal sealed class EfProjectRepository(AppDbContext db) : IProjectRepository
{
    public Task<Project?> GetByIdAsync(Guid projectId, CancellationToken ct) =>
        db.Projects.FirstOrDefaultAsync(p => p.Id == projectId, ct);
}

internal sealed class EfRatingRepository(AppDbContext db) : IRatingRepository
{
    public Task<bool> ExistsAsync(Guid projectId, Guid userId, CancellationToken ct) =>
        db.Ratings.AnyAsync(r => r.ProjectId == projectId && r.UserId == userId, ct);

    public void Add(Rating rating) => db.Ratings.Add(rating);
}

internal sealed class EfUserRepository(AppDbContext db) : IUserRepository
{
    public Task<string> GetEmailAsync(Guid userId, CancellationToken ct) =>
        db.Users.Where(u => u.Id == userId).Select(u => u.Email).SingleAsync(ct);
}

internal sealed class EfCatalogRanking(AppDbContext db) : ICatalogRanking
{
    // Правило порядка берётся из предметной области, EF Core переводит его в SELECT COUNT(*) ... WHERE ...
    public Task<int> CountRankedAboveAsync(Project work, CancellationToken ct) =>
        db.Projects.CountAsync(CatalogRanking.RankedAbove(work), ct);
}
