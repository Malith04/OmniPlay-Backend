using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlayVerse.Application.DTOs;
using PlayVerse.Application.Interfaces;
using PlayVerse.Domain.Entities;

namespace PlayVerse.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IPlayVerseStore store, IPasswordHasher hasher, ITokenService tokens) : ControllerBase
{
    [HttpPost("register")]
    public ActionResult<AuthResponse> Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.DisplayName))
        {
            return BadRequest(new { error = "Email, display name, and password are required." });
        }

        if (request.Password.Length < 6)
        {
            return BadRequest(new { error = "Password must be at least 6 characters." });
        }

        if (store.GetUserByEmail(request.Email) is not null)
        {
            return Conflict(new { error = "An account with that email already exists." });
        }

        var pin = string.IsNullOrWhiteSpace(request.ParentPin) ? "1234" : request.ParentPin.Trim();
        var user = new User
        {
            Email = request.Email.Trim().ToLowerInvariant(),
            DisplayName = request.DisplayName.Trim(),
            PasswordHash = hasher.Hash(request.Password),
            Role = request.Role,
            ParentPinHash = hasher.Hash(pin),
            Profile = new Profile
            {
                AvatarEmoji = string.IsNullOrWhiteSpace(request.AvatarEmoji) ? "🎮" : request.AvatarEmoji.Trim(),
                EloRating = 1000
            }
        };

        store.CreateUser(user);
        var token = tokens.GenerateToken(user);
        return Ok(new AuthResponse(token, ToDto(user)));
    }

    [HttpPost("login")]
    public ActionResult<AuthResponse> Login([FromBody] LoginRequest request)
    {
        var user = store.GetUserByEmail(request.Email ?? "");
        if (user is null || !hasher.Verify(request.Password ?? "", user.PasswordHash))
        {
            return Unauthorized(new { error = "Invalid email or password." });
        }

        var token = tokens.GenerateToken(user);
        return Ok(new AuthResponse(token, ToDto(user)));
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<UserDto> Me()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(idClaim, out var userId)) return Unauthorized();
        var user = store.GetUserById(userId);
        if (user is null) return NotFound();
        return Ok(ToDto(user));
    }

    public static UserDto ToDto(User u) => new(
        u.Id,
        u.Email,
        u.DisplayName,
        u.Role,
        u.Profile.AvatarEmoji,
        u.Profile.EloRating,
        u.Profile.TotalPoints,
        u.Profile.TotalGamesPlayed,
        u.Profile.TotalWins,
        u.Profile.StarsEarned,
        u.Profile.PreferredAudience
    );
}
