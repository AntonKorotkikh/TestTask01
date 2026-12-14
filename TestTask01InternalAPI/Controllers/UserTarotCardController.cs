using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;
using TestTask01InternalAPI.Services;

namespace TestTask01InternalAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserTarotCardController(UserTarotCardService service, ILogger<UserDiceController> logger) : ControllerBase
{
    [Authorize]
    [HttpPost("pickRandomCard")]
    public async Task<ActionResult<int>> PickRandomCard()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        try
        {
            var userTarotCard = await service.GetByOwnerId(userId);
            return await service.PickRandomCard(userTarotCard.Id);
        }
        catch (ItemNotFoundException<UserTarotCard>)
        {
            return await service.SetInitialCard(userId);
        }
        catch (CooldownStillInEffectException)
        {
            return Conflict("This action is still on cooldown");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/UserTarotCard/pickRandomCard: unexpected failure");
            return StatusCode(500, "Picking a random tarot card failed unexpectedly");
        }
    }
}