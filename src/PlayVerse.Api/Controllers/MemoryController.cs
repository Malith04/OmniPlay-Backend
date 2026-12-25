using Microsoft.AspNetCore.Mvc;
using PlayVerse.Application.DTOs;
using PlayVerse.Application.Services;
using PlayVerse.Domain.Enums;

namespace PlayVerse.Api.Controllers;

[ApiController]
[Route("api/games/memory")]
public class MemoryController(MemoryEngine engine) : ControllerBase
{
    [HttpPost("start")]
    public ActionResult<MemoryStartResponse> Start([FromBody] MemoryStartRequest? request)
    {
        var diff = request?.Difficulty ?? Difficulty.Medium;
        return Ok(engine.StartGame(diff));
    }

    [HttpPost("flip")]
    public ActionResult<MemoryFlipResponse> Flip([FromBody] MemoryFlipRequest request)
    {
        return Ok(engine.FlipCard(request));
    }
}
