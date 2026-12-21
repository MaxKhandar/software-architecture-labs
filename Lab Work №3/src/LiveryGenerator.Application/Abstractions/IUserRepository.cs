namespace LiveryGenerator.Application.Abstractions;

public interface IUserRepository
{
    /// <summary>Email пользователя: нужен, чтобы сервис уведомлений знал, куда отправить письмо.</summary>
    Task<string> GetEmailAsync(Guid userId, CancellationToken ct);
}
