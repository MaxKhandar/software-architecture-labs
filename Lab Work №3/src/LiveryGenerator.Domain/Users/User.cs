namespace LiveryGenerator.Domain.Users;

/// <summary>
/// Пользователь в объёме, нужном сценарию оценки: кому отправить письмо о топ-100.
/// Пароль, роли и активация относятся к другим сценариям (UC-06, UC-07) и здесь не нужны.
/// </summary>
public sealed class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = "";
    public string DisplayName { get; private set; } = "";

    private User() { } // для EF Core

    public User(Guid id, string email, string displayName)
    {
        Id = id;
        Email = email;
        DisplayName = displayName;
    }
}
