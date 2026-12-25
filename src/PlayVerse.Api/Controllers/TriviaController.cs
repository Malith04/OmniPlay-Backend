using Microsoft.AspNetCore.Mvc;
using PlayVerse.Application.DTOs;
using PlayVerse.Application.Services;
using PlayVerse.Domain.Enums;

namespace PlayVerse.Api.Controllers;

[ApiController]
[Route("api/games/trivia")]
public class TriviaController(TriviaEngine engine) : ControllerBase
{
    [HttpGet("deck")]
    public ActionResult<TriviaDeckResponse> Deck([FromQuery] string? topic = "All", [FromQuery] Difficulty difficulty = Difficulty.Medium)
    {
        return Ok(engine.GetDeck(topic, difficulty));
    }

    [HttpPost("answer")]
    public ActionResult<TriviaAnswerResponse> Answer([FromBody] TriviaAnswerRequest request)
    {
        return Ok(engine.SubmitAnswer(request));
    }
}
