using Microsoft.AspNetCore.Mvc;
using PlayVerse.Application.Interfaces;
using PlayVerse.Domain.Entities;
using PlayVerse.Domain.Enums;

namespace PlayVerse.Api.Controllers;

[ApiController]
[Route("api/games")]
public class GamesController(IPlayVerseStore store) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<Game>> GetGames([FromQuery] AudienceMode? audience = null)
    {
        return Ok(store.GetGames(audience));
    }

    [HttpGet("{slug}")]
    public ActionResult<Game> GetGame(string slug)
    {
        var game = store.GetGameBySlug(slug);
        if (game is null) return NotFound();
        return Ok(game);
    }
}
