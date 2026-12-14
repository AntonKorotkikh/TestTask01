using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TestTask01InternalAPI.DTOs;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Services;

namespace TestTask01InternalAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AccountController(AccountService service, ILogger<AccountController> logger) : ControllerBase
{
    [Authorize]
    [HttpGet("username")]
    public async Task<ActionResult<string>> GetUsername()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var userName = User.Identity?.Name;
        if (string.IsNullOrEmpty(userName))
            return Unauthorized();
        
        return userName;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> RegisterAccount(AccountCreationDto account)
    {
        try
        {
            var addedAccountId = await service.AddAccount(account);
            logger.LogInformation("POST api/Account/register: new account {UserId} added ok", addedAccountId);
            return Ok();
        }
        catch (DuplicateItemException)
        {
            logger.LogWarning("POST api/Account/register: account with the email {Email} already exists", account.Email);
            return BadRequest("Account with this email already exists");
        }
        catch (IdentityUserCreationFailureException e)
        {
            var errors = e.Errors.Select(error => $"{error.Code}: {error.Description}").ToList();
            logger.LogError("POST api/Account/register: unexpected failure during IdentityUser creation. Errors: {errors}", errors);
                
            return StatusCode(500, "Adding a new account failed unexpectedly");
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Account/register: unexpected failure");
            return StatusCode(500, "Adding a new account failed unexpectedly");
        }
    }
    
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> LogIn(AccountLoginDto account)
    {
        try
        {
            await service.LogIn(account);
            logger.LogInformation("POST api/Account/login: user with username {UserName} logged in ok", account.UserName);
            return Ok();
        }
        catch (LoginFailureException)
        {
            logger.LogInformation("POST api/Account/login: user with username {UserName} failed to log in", account.UserName);
            return Unauthorized();
        }
        catch (Exception e)
        {
            logger.LogError(e, "POST api/Account/login: unexpected failure");
            return StatusCode(500, "The attempt to log in failed unexpectedly");
        }
    }
}