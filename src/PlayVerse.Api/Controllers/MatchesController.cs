using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlayVerse.Application.DTOs;
using PlayVerse.Application.Interfaces;
using PlayVerse.Application.Services;
using PlayVerse.Domain.Entities;

namespace PlayVerse.Api.Controllers;

[ApiController]
[Route("api/matches")]
public class MatchesController(IPlayVerseStore store) : ControllerBase
{
    [Authorize]
    [HttpPost("submit")]
    public ActionResult<SubmitMatchResponse> Submit([FromBody] SubmitMatchRequest request)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(idClaim, out var userId)) return Unauthorized();

        var user = store.GetUserById(userId);
        if (user is null) return NotFound();

        var game = store.GetGameBySlug(request.GameSlug);
        var gameTitle = game?.Title ?? request.GameSlug;

        var multiplier = DifficultyHelper.GetMultiplier(request.Difficulty);
        var finalScore = DifficultyHelper.CalculateFinalScore(request.RawScore, request.Difficulty);
        var eloDelta = request.Won
            ? DifficultyHelper.GetWinElo(request.Difficulty)
            : DifficultyHelper.GetLossElo(request.Difficulty);

        user.Profile.EloRating = Math.Max(400, user.Profile.EloRating + eloDelta);
        user.Profile.TotalPoints += finalScore;
        user.Profile.TotalGamesPlayed += 1;
        if (request.Won) user.Profile.TotalWins += 1;
        user.Profile.StarsEarned += Math.Max(0, request.StarsAwarded);
        store.UpdateUser(user);

        var match = new MatchRecord
        {
            UserId = user.Id,
            DisplayName = user.DisplayName,
            GameSlug = request.GameSlug,
            GameTitle = gameTitle,
            Difficulty = request.Difficulty,
            RawScore = Math.Max(0, request.RawScore),
            FinalScore = finalScore,
            Multiplier = multiplier,
            Won = request.Won,
            EloDelta = eloDelta,
            EloAfter = user.Profile.EloRating,
            StarsAwarded = Math.Max(0, request.StarsAwarded),
            Summary = request.Summary,
            PlayedAt = DateTime.UtcNow
        };

        var lb = new LeaderboardEntry
        {
            GameSlug = request.GameSlug,
            UserId = user.Id,
            DisplayName = user.DisplayName,
            AvatarEmoji = user.Profile.AvatarEmoji,
            Difficulty = request.Difficulty,
            Score = finalScore,
            EloRating = user.Profile.EloRating,
            Won = request.Won,
            RecordedAt = DateTime.UtcNow
        };

        store.AddMatchRecord(match, lb);

        var rank = store.GetGlobalRank(user.Id);
        return Ok(new SubmitMatchResponse(
            ToDto(match),
            AuthController.ToDto(user),
            rank
        ));
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<MyMatchesResponse> Me()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(idClaim, out var userId)) return Unauthorized();

        var user = store.GetUserById(userId);
        if (user is null) return NotFound();

        var matches = store.GetMatchesByUser(user.Id, 50).Select(ToDto).ToList();
        var rank = store.GetGlobalRank(user.Id);

        return Ok(new MyMatchesResponse(rank, AuthController.ToDto(user), matches));
    }

    [HttpGet("rankings")]
    public ActionResult<IReadOnlyList<GlobalRankRowDto>> Rankings()
    {
        return Ok(store.GetGlobalRankings(50));
    }

    private static MatchRecordDto ToDto(MatchRecord m) => new(
        m.Id,
        m.GameSlug,
        m.GameTitle,
        m.Difficulty,
        m.RawScore,
        m.FinalScore,
        m.Multiplier,
        m.Won,
        m.EloDelta,
        m.EloAfter,
        m.StarsAwarded,
        m.Summary,
        m.PlayedAt
    );
}
