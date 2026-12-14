using LiveryGenerator.Application.Abstractions;
using LiveryGenerator.Application.Errors;
using LiveryGenerator.Domain.Projects;
using LiveryGenerator.Domain.Ratings;
using LiveryGenerator.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace LiveryGenerator.Infrastructure.Persistence;

/// <summary>
/// Подключение к PostgreSQL. Сопоставлены только таблицы и столбцы, нужные сценарию UC-11;
/// полная схема — в db/schema.sql и на ER-диаграмме.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Rating> Ratings => Set<Rating>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

    async Task IUnitOfWork.SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Проект изменил другой запрос между чтением и записью (проверка по xmin).
            throw new ConcurrentChangeException();
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Две одинаковые оценки пришли одновременно, вторую отклонил первичный ключ.
            throw new ConcurrentChangeException();
        }
    }
}
