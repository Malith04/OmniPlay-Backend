using Microsoft.AspNetCore.Mvc;
using PlayVerse.Application.DTOs;
using PlayVerse.Application.Services;
using PlayVerse.Domain.Enums;

namespace PlayVerse.Api.Controllers;

[ApiController]
[Route("api/games/wordle")]
public class WordleController(WordleEngine engine) : ControllerBase
{
    [HttpGet("daily-info")]
    public ActionResult<WordleDailyInfoResponse> DailyInfo([FromQuery] Difficulty difficulty = Difficulty.Medium)
    {
        return Ok(engine.GetDailyInfo(difficulty));
    }

    [HttpPost("practice/start")]
    public ActionResult<WordlePracticeStartResponse> StartPractice([FromBody] WordlePracticeStartRequest? request)
    {
        var diff = request?.Difficulty ?? Difficulty.Medium;
        return Ok(engine.StartPractice(diff));
    }

    [HttpPost("guess")]
    public ActionResult<WordleGuessResponse> Guess([FromBody] WordleGuessRequest request)
    {
        return Ok(engine.SubmitGuess(request));
    }
}
