using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;
using TestTask01InternalAPI.Services;

namespace TestTask01InternalAPI.Controllers;

[Route("api/[controller]")]
public class HabitController(
    HabitService service,
    UserDataService userDataService,
    ILogger<InterestController> logger,
    IAuthorizationService authorizationService) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<long>> AddHabit(string title)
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
            logger.LogError(e, "POST api/Habit: unexpected failure during user data fetch");
            return StatusCode(500, "Adding the habit failed unexpectedly");
        }

        long habitId;
        try
        {
            var newHabit = new Habit
            {
                Owner = userData.Owner,
                Title = title
            };

            habitId = await service.Add(newHabit, userData);
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Habit: unexpected failure during habit addition");
            return StatusCode(500, "Adding the habit failed unexpectedly");
        }

        return habitId;
    }
    
    [Authorize]
    [HttpDelete("{id:long}")]
    public async Task<ActionResult<long>> RemoveHabit(long id)
    {
        Habit habit;
        try
        {
            habit = await service.GetById(id);
        }
        catch (ItemNotFoundException<Habit>)
        {
            logger.LogWarning("DELETE api/Habit/{HabitId}: habit with this ID was not found", id);
            return NotFound($"Habit with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "DELETE api/Habit/{HabitId}: unexpected failure during habit fetch", id);
            return StatusCode(500, "Habit deletion failed unexpectedly");
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();
        var authorizationResult = await authorizationService.AuthorizeAsync(User, habit, "SameAccountPolicy");
        if (!authorizationResult.Succeeded)
        {
            logger.LogInformation("DELETE api/Habit/{HabitId}: denied access attempt by account {UserId}", id, userId);
            return Forbid();
        }

        try
        {
            await service.RemoveById(id);
        }
        catch (ItemNotFoundException<Habit>)
        {
            logger.LogWarning("DELETE api/Habit/{HabitId}: habit with this ID was not found", id);
            return NotFound($"Habit with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "DELETE api/Habit/{HabitId}: unexpected failure during habit deletion", id);
            return StatusCode(500, "Habit deletion failed unexpectedly");
        }
        
        return Ok();
    }

    [Authorize]
    [HttpPost("{id:long}/updateTitle")]
    public async Task<ActionResult> UpdateTitle(long id, string newTitle)
    {
        Habit habit;
        try
        {
            habit = await service.GetById(id);
        }
        catch (ItemNotFoundException<Habit>)
        {
            logger.LogWarning("POST api/Habit/{HabitId}/updateTitle: habit with this ID was not found", id);
            return NotFound($"Habit with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Habit/{HabitId}/updateTitle: unexpected failure during habit fetch", id);
            return StatusCode(500, "Updating the habit title update failed unexpectedly");
        }

        var authorizationResult = await authorizationService.AuthorizeAsync(User, habit, "SameAccountPolicy");
        if (!authorizationResult.Succeeded)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            logger.LogInformation("POST api/Habit/{HabitId}/updateTitle: denied access attempt by account {UserId}", id, userId);
            return Forbid();
        }

        try
        {
            await service.UpdateTitle(id, newTitle);
            return Ok();
        }
        catch (ItemNotFoundException<Habit>)
        {
            logger.LogWarning("POST api/Habit/{HabitId}/updateTitle: habit with this ID was not found", id);
            return NotFound($"Habit with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Habit/{HabitId}/updateTitle: unexpected failure during title update", id);
            return StatusCode(500, "Updating the habit title update failed unexpectedly");
        }
    }

    [Authorize]
    [HttpPost("{id:long}/addDateFollowedOn")]
    public async Task<ActionResult> AddDateFollowedOn(long id, DateOnly date)
    {
        Habit habit;
        try
        {
            habit = await service.GetById(id);
        }
        catch (ItemNotFoundException<Habit>)
        {
            logger.LogWarning("POST api/Habit/{HabitId}/addDateFollowedOn/{date}: habit with this ID was not found", id, date);
            return NotFound($"Habit with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Habit/{HabitId}/addDateFollowedOn/{date}: unexpected failure during habit fetch", id, date);
            return StatusCode(500, "Adding a date the habit was followed on failed unexpectedly");
        }

        var authorizationResult = await authorizationService.AuthorizeAsync(User, habit, "SameAccountPolicy");
        if (!authorizationResult.Succeeded)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            logger.LogInformation("POST api/Habit/{HabitId}/addDateFollowedOn/{date}: denied access attempt by account {UserId}", id, date, userId);
            return Forbid();
        }

        try
        {
            await service.AddDateFollowedOn(id, date);
            return Ok();
        }
        catch (ItemNotFoundException<Habit>)
        {
            logger.LogWarning("POST api/Habit/{HabitId}/addDateFollowedOn/{date}: habit with this ID was not found", id, date);
            return NotFound($"Habit with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Habit/{HabitId}/addDateFollowedOn/{date}: unexpected failure during addition of date the habit was followed on", id, date);
            return StatusCode(500, "Adding a date the habit was followed on failed unexpectedly");
        }
    }

    [Authorize]
    [HttpPost("{id:long}/removeDateFollowedOn")]
    public async Task<ActionResult> RemoveDateFollowedOn(long id, DateOnly date)
    {
        Habit habit;
        try
        {
            habit = await service.GetById(id);
        }
        catch (ItemNotFoundException<Habit>)
        {
            logger.LogWarning("POST api/Habit/{HabitId}/removeDateFollowedOn/{date}: habit with this ID was not found", id, date);
            return NotFound($"Habit with the ID {id} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Habit/{HabitId}/removeDateFollowedOn/{date}: unexpected failure during habit fetch", id, date);
            return StatusCode(500, "Removing a date the habit was followed on failed unexpectedly");
        }

        var authorizationResult = await authorizationService.AuthorizeAsync(User, habit, "SameAccountPolicy");
        if (!authorizationResult.Succeeded)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            logger.LogInformation("POST api/Habit/{HabitId}/removeDateFollowedOn/{date}: denied access attempt by account {UserId}", id, date, userId);
            return Forbid();
        }

        try
        {
            await service.RemoveDateFollowedOn(id, date);
            return Ok();
        }
        catch (ItemNotFoundException<Habit>)
        {
            logger.LogWarning("POST api/Habit/{HabitId}/removeDateFollowedOn/{date}: habit with this ID was not found", id, date);
            return NotFound($"Habit with the ID {id} was not found");
        }
        catch (ItemNotFoundException<DateOnly>)
        {
            logger.LogWarning("POST api/Habit/{HabitId}/removeDateFollowedOn/{date}: record of habit having being followed on this date was not found", id, date);
            return NotFound($"Record of habit having being followed on date {date} was not found");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Habit/{HabitId}/removeDateFollowedOn/{date}: unexpected failure during removal of date the habit was followed on", id, date);
            return StatusCode(500, "Removing a date the habit was followed on failed unexpectedly");
        }
    }
}