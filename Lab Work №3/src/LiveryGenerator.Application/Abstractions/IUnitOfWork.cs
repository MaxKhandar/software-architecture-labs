namespace LiveryGenerator.Application.Abstractions;

/// <summary>Сохраняет все изменения сценария одной транзакцией.</summary>
public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct);
}
