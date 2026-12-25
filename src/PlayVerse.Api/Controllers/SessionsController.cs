using Microsoft.AspNetCore.Mvc;
using PlayVerse.Application.DTOs;
using PlayVerse.Application.Interfaces;

namespace PlayVerse.Api.Controllers;

[ApiController]
[Route("api/sessions")]
public class SessionsController(IGameRoomManager roomManager) : ControllerBase
{
    [HttpPost("create")]
    public ActionResult<RoomStateDto> Create([FromBody] CreateSessionRequest request)
    {
        var playerId = $"p-{Guid.NewGuid():N}"[..12];
        var room = roomManager.CreateRoom(
            request.GameSlug,
            request.Difficulty,
            request.AudienceMode,
            Math.Clamp(request.TeamSize, 1, 10),
            playerId,
            request.DisplayName ?? "Host",
            request.AvatarEmoji ?? "🎮"
        );

        return Ok(new
        {
            room,
            playerId
        });
    }

    [HttpPost("join")]
    public ActionResult Join([FromBody] JoinSessionRequest request)
    {
        var playerId = $"p-{Guid.NewGuid():N}"[..12];
        var (success, error, room) = roomManager.JoinRoom(
            request.RoomCode,
            "",
            playerId,
            request.DisplayName ?? "Guest",
            request.AvatarEmoji ?? "✨"
        );

        if (!success || room is null)
        {
            return BadRequest(new { error = error ?? "Unable to join room." });
        }

        return Ok(new
        {
            room,
            playerId
        });
    }

    [HttpGet("{roomCode}")]
    public ActionResult<RoomStateDto> Get(string roomCode)
    {
        var room = roomManager.GetRoom(roomCode);
        if (room is null) return NotFound(new { error = "Room not found." });
        return Ok(room);
    }
}
