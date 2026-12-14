using Microsoft.AspNetCore.Identity;
using TestTask01InternalAPI.DTOs;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;

namespace TestTask01InternalAPI.Services;

public class AccountService(UserManager<IdentityUser> userManager, UserDataService userDataService, SignInManager<IdentityUser> signInManager)
{
    public async Task<IdentityUser> GetAccount(string id)
    {
        var account = await userManager.FindByIdAsync(id);
        return account ?? throw new ItemNotFoundException<IdentityUser>();
    }

    public async Task<string> AddAccount(AccountCreationDto accountDto)
    {
        if (await userManager.FindByEmailAsync(accountDto.Email) != null)
            throw new DuplicateItemException();
        
        var user = new IdentityUser { UserName = accountDto.UserName, Email = accountDto.Email };
        var result = await userManager.CreateAsync(user, accountDto.Password);
        
        if (!result.Succeeded)
            throw new IdentityUserCreationFailureException(result.Errors);

        await userDataService.CreateInitialUserDataForNewAccount(user, accountDto.Birthday);

        return user.Id;
    }

    public async Task LogIn(AccountLoginDto account)
    {
        var result = await signInManager.PasswordSignInAsync(account.UserName, account.Password, isPersistent: true, lockoutOnFailure: false);

        if (!result.Succeeded)
            throw new LoginFailureException();
    }
}