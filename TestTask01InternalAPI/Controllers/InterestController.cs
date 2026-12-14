using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestTask01InternalAPI.DTOs;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;
using TestTask01InternalAPI.Services;

namespace TestTask01InternalAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InterestController(
    InterestService service,
    UserDataService userDataService,
    ILogger<InterestController> logger,
    IAuthorizationService authorizationService) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<long>> AddInterest(string title)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        UserData userData; 
        try
        {
            userData = await userDataService.GetByOwnerId(userId);
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Interest: unexpected failure during user data fetch");
            return StatusCode(500, "Adding the interest failed unexpectedly");
        }

        long interestId;
        try
        {
            var newInterest = new Interest
            {
                Owner = userData.Owner,
                Title = title
            };

            interestId = await service.Add(newInterest, userData);
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Interest: unexpected failure during interest addition");
            return StatusCode(500, "Adding the interest failed unexpectedly");
        }

        return interestId;
    }
    
    [Authorize]
    [HttpDelete("{id:long}")]
    public async Task<ActionResult<long>> RemoveInterest(long id)
    {
        Interest interest;
        try
        {
            interest = await service.GetById(id);
        }
        catch (ItemNotFoundException<Habit>)
        {
            logger.LogWarning("DELETE api/Interest/{InterestId}: interest with this ID was not found", id);
            return NotFound($"Interest with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "DELETE api/Interest/{InterestId}: unexpected failure during interest fetch", id);
            return StatusCode(500, "Interest deletion failed unexpectedly");
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();
        var authorizationResult = await authorizationService.AuthorizeAsync(User, interest, "SameAccountPolicy");
        if (!authorizationResult.Succeeded)
        {
            logger.LogInformation("DELETE api/Interest/{InterestId}: denied access attempt by account {UserId}", id, userId);
            return Forbid();
        }

        try
        {
            await service.RemoveById(id);
        }
        catch (ItemNotFoundException<Interest>)
        {
            logger.LogWarning("DELETE api/Interest/{InterestId}: interest with this ID was not found", id);
            return NotFound($"Interest with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "DELETE api/Interest/{InterestId}: unexpected failure during interest deletion", id);
            return StatusCode(500, "Interest deletion failed unexpectedly");
        }
        
        return Ok();
    }

    [Authorize]
    [HttpPost("{id:long}/like")]
    public async Task<ActionResult<int>> ProcessLikeAndGetNewPriority(long id)
    {
        Interest interest;
        try
        {
            interest = await service.GetById(id);
        }
        catch (ItemNotFoundException<Interest>)
        {
            logger.LogWarning("POST api/Interest/{InterestId}/like: interest with this ID was not found", id);
            return NotFound($"Interest with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Interest/{InterestId}/like: unexpected failure during interest fetch", id);
            return StatusCode(500, "Processing the dislike failed unexpectedly");
        }

        var authorizationResult = await authorizationService.AuthorizeAsync(User, interest, "SameAccountPolicy");
        if (!authorizationResult.Succeeded)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            logger.LogInformation("POST api/Interest/{InterestId}/like: denied access attempt by account {UserId}", id, userId);
            return Forbid();
        }

        try
        {
            var newPriority = await service.ProcessLikeAndGetNewPriority(id);
            return newPriority;
        }
        catch (ItemNotFoundException<Interest>)
        {
            logger.LogWarning("POST api/Interest/{InterestId}/like: interest with this ID was not found", id);
            return NotFound($"Interest with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Interest/{InterestId}/like: unexpected failure during like processing", id);
            return StatusCode(500, "Processing the like failed unexpectedly");
        }
    }

    [Authorize]
    [HttpPost("{id:long}/dislike")]
    public async Task<ActionResult<int>> ProcessDislikeAndGetNewPriority(long id, string url)
    {
        Interest interest;
        try
        {
            interest = await service.GetById(id);
        }
        catch (ItemNotFoundException<Interest>)
        {
            logger.LogWarning("POST api/Interest/{InterestId}/dislike: interest with this ID was not found", id);
            return NotFound($"Interest with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Interest/{InterestId}/dislike: unexpected failure during interest fetch", id);
            return StatusCode(500, "Processing the dislike failed unexpectedly");
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var authorizationResult = await authorizationService.AuthorizeAsync(User, interest, "SameAccountPolicy");
        if (!authorizationResult.Succeeded)
        {
            logger.LogInformation("POST api/Interest/{InterestId}/dislike: denied access attempt by account {UserId}", id, userId);
            return Forbid();
        }

        try
        {
            var newPriority = await service.ProcessDislikeAndGetNewPriority(id, url, userId!);
            return newPriority;
        }
        catch (ItemNotFoundException<Interest>)
        {
            logger.LogWarning("POST api/Interest/{InterestId}/dislike: interest with this ID was not found", id);
            return NotFound($"Interest with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Interest/{InterestId}/dislike: unexpected failure during dislike processing", id);
            return StatusCode(500, "Processing the dislike failed unexpectedly");
        }
    }
}