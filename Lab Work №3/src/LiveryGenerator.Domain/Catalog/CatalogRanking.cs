using System.Linq.Expressions;
using LiveryGenerator.Domain.Projects;

namespace LiveryGenerator.Domain.Catalog;

/// <summary>
/// Правило порядка работ в каталоге (FR-12): выше та работа, у которой больше средняя оценка,
/// при равной средней — больше оценок. Правило записано один раз в виде выражения:
/// EF Core переводит его в SQL, а хранилище в памяти выполняет как обычную функцию.
/// </summary>
public static class CatalogRanking
{
    public const int TopSize = 100;

    /// <summary>Работы каталога, которые стоят выше <paramref name="work"/>.</summary>
    public static Expression<Func<Project, bool>> RankedAbove(Project work)
    {
        // Значения копируются в локальные переменные: в SQL они станут параметрами.
        var id = work.Id;
        long sum = work.RatingSum;
        long count = work.RatingCount;

        // Средние сравниваются без деления: a/b > c/d  ⇔  a·d > c·b (при b, d > 0).
        return p => p.Id != id
                    && p.Visibility == ProjectVisibility.Published
                    && p.HiddenAt == null
                    && p.RatingCount > 0
                    && ((long)p.RatingSum * count > sum * p.RatingCount
                        || ((long)p.RatingSum * count == sum * p.RatingCount && p.RatingCount > count));
    }
}
