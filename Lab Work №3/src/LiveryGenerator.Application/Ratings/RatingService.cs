using LiveryGenerator.Application.Abstractions;
using LiveryGenerator.Application.Events;
using LiveryGenerator.Domain.Errors;
using LiveryGenerator.Domain.Ratings;

namespace LiveryGenerator.Application.Ratings;

/// <summary>
/// Сценарий UC-11 «Оценить работу» [FR-13], пересчёт рейтинга [FR-12]
/// и событие о входе в топ-100 [FR-16].
/// Служба только управляет шагами: правила проверяет Project, хранение — репозитории,
/// доставку события — IEventPublisher.
/// </summary>
public sealed class RatingService(
    IProjectRepository projects,
    IRatingRepository ratings,
    IUserRepository users,
    ICatalogRanking ranking,
    IUnitOfWork unitOfWork,
    IEventPublisher events,
    TimeProvider clock)
{
    public async Task<RateWorkResult> RateAsync(RateWorkCommand command, CancellationToken ct)
    {
        var score = Score.From(command.Score);

        var work = await projects.GetByIdAsync(command.WorkId, ct)
                   ?? throw new WorkNotFoundException(command.WorkId);
        var alreadyRated = await ratings.ExistsAsync(work.Id, command.RaterId, ct);
        var now = clock.GetUtcNow();

        var rating = work.Rate(command.RaterId, score, alreadyRated, now);
        ratings.Add(rating);

        var worksAbove = await ranking.CountRankedAboveAsync(work, ct);
        var enteredTop100 = work.TryMarkEnteredTop100(worksAbove, now);

        // Оценка, новый рейтинг и отметка о топ-100 сохраняются одной транзакцией.
        await unitOfWork.SaveChangesAsync(ct);

        if (enteredTop100)
        {
            var authorEmail = await users.GetEmailAsync(work.OwnerId, ct);
            await events.PublishAsync(new WorkEnteredTop100(
                EventId: Guid.NewGuid(),
                OccurredAt: now,
                WorkId: work.Id,
                WorkTitle: work.Title,
                AuthorId: work.OwnerId,
                AuthorEmail: authorEmail,
                Place: worksAbove + 1), ct);
        }

        return new RateWorkResult(work.Id, work.AverageRating, work.RatingCount, Place: worksAbove + 1);
    }
}
