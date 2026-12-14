using System.Security.Claims;

namespace LiveryGenerator.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Идентификатор пользователя из JWT (claim sub, в ASP.NET Core — NameIdentifier).</summary>
    public static Guid GetUserId(this ClaimsPrincipal user) =>
        Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? throw new InvalidOperationException("В токене нет идентификатора пользователя"));
}
