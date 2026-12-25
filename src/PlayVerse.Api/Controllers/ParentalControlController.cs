using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using PlayVerse.Application.DTOs;
using PlayVerse.Application.Interfaces;

namespace PlayVerse.Api.Controllers;

[ApiController]
[Route("api/parental-control")]
public class ParentalControlController(IPlayVerseStore store, IPasswordHasher hasher) : ControllerBase
{
    [HttpPost("verify-pin")]
    public ActionResult<VerifyPinResponse> VerifyPin([FromBody] VerifyPinRequest request)
    {
        var pin = (request.Pin ?? "").Trim();
        if (pin.Length != 4 || !pin.All(char.IsDigit))
        {
            return Ok(new VerifyPinResponse(false, "Please enter a 4-digit numeric PIN."));
        }

        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(idClaim, out var userId))
        {
            var user = store.GetUserById(userId);
            if (user is not null && hasher.Verify(pin, user.ParentPinHash))
            {
                return Ok(new VerifyPinResponse(true, "Parent PIN verified."));
            }
        }

        // Default demo PIN fallback for guests / quick testing
        if (pin == "1234")
        {
            return Ok(new VerifyPinResponse(true, "Parent PIN verified."));
        }

        return Ok(new VerifyPinResponse(false, "Incorrect Parent PIN. Default is 1234."));
    }
}
