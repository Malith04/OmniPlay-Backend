using Microsoft.AspNetCore.Mvc;
using PlayVerse.Application.DTOs;
using PlayVerse.Application.Interfaces;
using PlayVerse.Domain.Enums;

namespace PlayVerse.Api.Controllers;

[ApiController]
[Route("api/leaderboard")]
public class LeaderboardController(IPlayVerseStore store) : ControllerBase
{
    [HttpGet("{gameSlug}")]
    public ActionResult<IReadOnlyList<LeaderboardRowDto>> Get(
        string gameSlug,
        [FromQuery] string timeframe = "alltime",
        [FromQuery] string difficulty = "all")
    {
        var tf = timeframe.Equals("daily", StringComparison.OrdinalIgnoreCase)
            ? Timeframe.Daily
            : Timeframe.AllTime;

        Difficulty? diffFilter = null;
        if (!difficulty.Equals("all", StringComparison.OrdinalIgnoreCase) &&
            Enum.TryParse<Difficulty>(difficulty, true, out var parsed))
        {
            diffFilter = parsed;
        }

        var entries = store.GetLeaderboard(gameSlug, tf, diffFilter, 50)
            .Select((e, idx) => new LeaderboardRowDto(
                idx + 1,
                e.UserId,
                e.DisplayName,
                e.AvatarEmoji,
                e.Difficulty,
                e.Score,
                e.EloRating,
                e.Won,
                e.RecordedAt
            ))
            .ToList();

        return Ok(entries);
    }
}
