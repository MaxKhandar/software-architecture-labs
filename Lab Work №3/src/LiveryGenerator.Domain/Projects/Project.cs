using LiveryGenerator.Domain.Catalog;
using LiveryGenerator.Domain.Errors;
using LiveryGenerator.Domain.Ratings;

namespace LiveryGenerator.Domain.Projects;

/// <summary>
/// Облачный проект. Опубликованный и не скрытый проект — это «работа» в каталоге.
/// Здесь только то, что нужно сценарию UC-11: видимость, скрытие и рейтинг.
/// </summary>
public sealed class Project
{
    public Guid Id { get; private set; }
    public Guid OwnerId { get; private set; }
    public string Title { get; private set; } = "";
    public ProjectVisibility Visibility { get; private set; }
    public DateTimeOffset? HiddenAt { get; private set; }

    // Сумма и количество оценок хранятся в проекте, чтобы не пересчитывать
    // среднее по всем оценкам при каждом показе каталога (FR-12).
    public int RatingSum { get; private set; }
    public int RatingCount { get; private set; }

    /// <summary>Когда работа впервые вошла в топ-100. Письмо об этом отправляется один раз.</summary>
    public DateTimeOffset? EnteredTop100At { get; private set; }

    public double AverageRating => RatingCount == 0 ? 0 : (double)RatingSum / RatingCount;

    public bool IsInCatalog => Visibility == ProjectVisibility.Published && HiddenAt is null;

    private Project() { } // для EF Core

    public Project(Guid id, Guid ownerId, string title)
    {
        Id = id;
        OwnerId = ownerId;
        Title = title;
        Visibility = ProjectVisibility.Private; // FR-10: по умолчанию приватный
    }

    public void Publish() => Visibility = ProjectVisibility.Published;   // UC-09

    public void Hide(DateTimeOffset now) => HiddenAt = now;               // UC-13

    /// <summary>
    /// UC-11 [FR-13]. Проверяет правила оценки и учитывает её в рейтинге.
    /// Сначала все проверки, потом изменение состояния: при ошибке проект не меняется.
    /// </summary>
    public Rating Rate(Guid raterId, Score score, bool alreadyRatedByRater, DateTimeOffset now)
    {
        if (!IsInCatalog)
            throw new WorkNotFoundException(Id);
        if (raterId == OwnerId)
            throw new CannotRateOwnWorkException();
        if (alreadyRatedByRater)
            throw new AlreadyRatedException();

        RatingSum += score.Value;
        RatingCount++;
        return new Rating(Id, raterId, score, now);
    }

    /// <summary>
    /// Отмечает первое попадание в топ-100. Возвращает true, только если работа вошла туда впервые:
    /// по этому признаку отправляется уведомление (UC-14 extend UC-11).
    /// </summary>
    public bool TryMarkEnteredTop100(int worksRankedAbove, DateTimeOffset now)
    {
        if (EnteredTop100At is not null || worksRankedAbove >= CatalogRanking.TopSize)
            return false;

        EnteredTop100At = now;
        return true;
    }
}
