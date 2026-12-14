using LiveryGenerator.Domain.Projects;
using LiveryGenerator.Domain.Ratings;
using LiveryGenerator.Domain.Users;

namespace LiveryGenerator.Infrastructure.InMemory;

/// <summary>
/// Данные в памяти процесса для запуска без Docker (режим Infrastructure:Mode = InMemory).
/// Заполняется теми же демо-данными, что и db/seed.sql.
/// </summary>
public sealed class InMemoryStore
{
    public object Sync { get; } = new();
    public List<User> Users { get; } = [];
    public List<Project> Projects { get; } = [];
    public List<Rating> Ratings { get; } = [];

    public InMemoryStore(TimeProvider clock) => DemoData.Fill(this, clock.GetUtcNow());
}

/// <summary>Демо-данные. Идентификаторы совпадают с db/seed.sql и requests.http.</summary>
public static class DemoData
{
    public static readonly Guid Maxim = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid Alexey = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid Irina = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static readonly Guid SakuraLivery = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001");
    public static readonly Guid DriftKingSticker = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000002");
    public static readonly Guid PrivateDraft = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000003");
    public static readonly Guid HiddenWork = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000004");

    internal static void Fill(InMemoryStore store, DateTimeOffset now)
    {
        store.Users.AddRange([
            new User(Maxim, "maxim@example.com", "Максим"),
            new User(Alexey, "alexey@example.com", "Алексей"),
            new User(Irina, "irina@example.com", "Ирина"),
        ]);

        var sakura = new Project(SakuraLivery, Maxim, "AE86 «Сакура»");
        sakura.Publish();
        var driftKing = new Project(DriftKingSticker, Alexey, "Наклейка «Drift King»");
        driftKing.Publish();
        var draft = new Project(PrivateDraft, Maxim, "Черновик S13");
        var hidden = new Project(HiddenWork, Alexey, "Работа с чужим логотипом");
        hidden.Publish();
        hidden.Hide(now);
        store.Projects.AddRange([sakura, driftKing, draft, hidden]);

        // Ирина уже оценила «Сакуру» на 5, после этого работа вошла в топ-100.
        store.Ratings.Add(sakura.Rate(Irina, Score.From(5), alreadyRatedByRater: false, now));
        sakura.TryMarkEnteredTop100(worksRankedAbove: 0, now);
    }
}
