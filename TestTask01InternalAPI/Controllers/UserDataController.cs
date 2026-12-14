using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestTask01InternalAPI.DTOs;
using TestTask01InternalAPI.Models;
using TestTask01InternalAPI.Services;

namespace TestTask01InternalAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserDataController(UserDataService service, ILogger<InterestController> logger) : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<UserDataResponseDto>> Get()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        try
        {
            var userData = await service.GetByOwnerId(userId);
            return ToResponseDto(userData);
        }
        catch (Exception e)
        {
            logger.LogError(e, "GET api/UserData: unexpected failure during user data fetch for user {UserId}", userId);
            return StatusCode(500, "Fetching user data failed unexpectedly");
        }
    }

    [Authorize]
    [HttpPost("updateBirthday")]
    public async Task<ActionResult> UpdateBirthday(DateOnly newBirthday)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();
        
        try
        {
            var userData = await service.GetByOwnerId(userId);
            await service.UpdateBirthday(userData.Id, newBirthday);
            return Ok();
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/UserData/updateBirthday: unexpected failure during birthday update for user {UserId}", userId);
            return StatusCode(500, "Updating the birthday failed unexpectedly");
        }
    }
    
    [Authorize]
    [HttpPost("resetPreferences")]
    public async Task<ActionResult> ResetPreferences()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();
        
        try
        {
            var userData = await service.GetByOwnerId(userId);
            await service.ResetPreferencesInformation(userData);
            return Ok();
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/UserData/resetPreferences: unexpected failure during preferences reset attempt for user {UserId}", userId);
            return StatusCode(500, "Preferences reset failed unexpectedly");
        }
    }

    private UserDataResponseDto ToResponseDto(UserData userData)
    {
        var userDiceResponseDto = userData.Dice == null ? null : UserDiceService.ToResponseDto(userData.Dice);
        
        var userTarotCardResponseDto = userData.TarotCard == null ? null : UserTarotCardService.ToResponseDto(userData.TarotCard);
        
        var habitResponseDtoList = userData.Habits.Select(HabitService.ToResponseDto).ToList();

        var interestResponseDtoList = userData.Interests.Select(InterestService.ToResponseDto).ToList();

        return new UserDataResponseDto()
        {
            Id = userData.Id,
            Birthday = userData.Birthday,
            Dice = userDiceResponseDto,
            TarotCard = userTarotCardResponseDto,
            Habits = habitResponseDtoList,
            Interests = interestResponseDtoList,
            NewsUrlsMarkedUninteresting = userData.NewsUrlsMarkedUninteresting
        };
    }
}