namespace LiveryGenerator.Domain.Ratings;

/// <summary>
/// Оценка, которую пользователь поставил работе. Ключ — пара (ProjectId, UserId),
/// поэтому база данных тоже не даст поставить вторую оценку той же работе.
/// </summary>
public sealed class Rating
{
    public Guid ProjectId { get; private set; }
    public Guid UserId { get; private set; }
    public int Score { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Rating() { } // для EF Core

    // internal: создать оценку можно только через Project.Rate, где проверяются правила.
    internal Rating(Guid projectId, Guid userId, Score score, DateTimeOffset createdAt)
    {
        ProjectId = projectId;
        UserId = userId;
        Score = score.Value;
        CreatedAt = createdAt;
    }
}
