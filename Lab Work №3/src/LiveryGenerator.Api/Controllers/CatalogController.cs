using LiveryGenerator.Api.Auth;
using LiveryGenerator.Api.Contracts;
using LiveryGenerator.Application.Ratings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LiveryGenerator.Api.Controllers;

/// <summary>
/// Каталог опубликованных работ. В ЛР №3 реализовано только действие UC-11 «Оценить работу»;
/// просмотр каталога, код работы и скрытие (FR-11, FR-14, FR-15) — другие сценарии.
/// </summary>
[ApiController]
[Route("api/catalog/works")]
public sealed class CatalogController(RatingService ratingService) : ControllerBase
{
    /// <summary>UC-11 [FR-13]: игрок ставит оценку от 1 до 5 чужой опубликованной работе.</summary>
    /// <response code="200">Оценка учтена, возвращён новый рейтинг</response>
    /// <response code="400">Оценка вне диапазона 1–5</response>
    /// <response code="401">Пользователь не вошёл в аккаунт</response>
    /// <response code="403">Это работа самого пользователя</response>
    /// <response code="404">Работа не найдена, приватная или скрыта</response>
    /// <response code="409">Пользователь уже оценил эту работу</response>
    [HttpPost("{workId:guid}/ratings")]
    [Authorize]
    public async Task<ActionResult<RateWorkResponse>> RateWork(Guid workId, RateWorkRequest request, CancellationToken ct)
    {
        var command = new RateWorkCommand(workId, User.GetUserId(), request.Score);
        var result = await ratingService.RateAsync(command, ct);
        return Ok(RateWorkResponse.From(result));
    }
}
