using LiveryGenerator.Application.Ratings;

namespace LiveryGenerator.Api.Contracts;

/// <summary>Тело запроса POST /api/catalog/works/{workId}/ratings.</summary>
public sealed record RateWorkRequest(int Score);

/// <summary>Ответ: новый рейтинг работы и её место в каталоге.</summary>
public sealed record RateWorkResponse(Guid WorkId, double AverageRating, int RatingCount, int Place)
{
    public static RateWorkResponse From(RateWorkResult result) =>
        new(result.WorkId, Math.Round(result.AverageRating, 2), result.RatingCount, result.Place);
}
