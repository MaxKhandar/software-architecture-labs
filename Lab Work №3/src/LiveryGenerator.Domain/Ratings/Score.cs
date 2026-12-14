using LiveryGenerator.Domain.Errors;

namespace LiveryGenerator.Domain.Ratings;

/// <summary>
/// Оценка работы от 1 до 5 (FR-13). Диапазон проверяется только здесь:
/// получить объект Score с неверным значением невозможно.
/// </summary>
public readonly record struct Score
{
    public const int Min = 1;
    public const int Max = 5;

    public int Value { get; }

    private Score(int value) => Value = value;

    public static Score From(int value) =>
        value is >= Min and <= Max ? new Score(value) : throw new InvalidScoreException(value);
}
