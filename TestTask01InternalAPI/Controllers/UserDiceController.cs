using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TestTask01InternalAPI.DTOs;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;
using TestTask01InternalAPI.Services;

namespace TestTask01InternalAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserDiceController(UserDiceService service, ILogger<UserDiceController> logger) : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<int>> GetValue()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();
        
        try
        {
            var userDice = await service.GetByOwnerId(userId);
            return userDice.Value;
        }
        catch (Exception e)
        {
            logger.LogError(e, "GET api/UserDice: unexpected failure during dice value fetch for user {UserId}", userId);
            return StatusCode(500, "Fetching the dice value failed unexpectedly");
        }
    }

    [Authorize]
    [HttpPost("roll")]
    public async Task<ActionResult<int>> Roll()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        try
        {
            var userDice = await service.GetByOwnerId(userId);
            return await service.Roll(userDice.Id);
        }
        catch (ItemNotFoundException<UserDice>)
        {
            return await service.SetInitialDice(userId);
        }
        catch (CooldownStillInEffectException)
        {
            return Conflict("This action is still on cooldown");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/UserDice/roll: unexpected failure during dice roll for user {UserId}", userId);
            return StatusCode(500, "Rolling the dice failed unexpectedly");
        }
    }
}