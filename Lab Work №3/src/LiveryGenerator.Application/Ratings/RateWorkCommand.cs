namespace LiveryGenerator.Application.Ratings;

/// <summary>Входные данные сценария UC-11: кто, какую работу и как оценил.</summary>
public sealed record RateWorkCommand(Guid WorkId, Guid RaterId, int Score);

/// <summary>Результат сценария: новый рейтинг работы и её место в каталоге.</summary>
public sealed record RateWorkResult(Guid WorkId, double AverageRating, int RatingCount, int Place);
