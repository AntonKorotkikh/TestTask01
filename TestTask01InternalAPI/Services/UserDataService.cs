using Microsoft.AspNetCore.Identity;
using TestTask01InternalAPI.Models;
using TestTask01InternalAPI.Repositories;

namespace TestTask01InternalAPI.Services;

public class UserDataService(UserDataRepository repository)
{
    public async Task<UserData> GetByOwnerId(string ownerId)
    {
        return await repository.GetByOwnerId(ownerId);
    }
    
    public async Task UpdateBirthday(long userDataId, DateOnly newBirthday)
    {
        await repository.UpdateBirthday(userDataId, newBirthday);
    }

    public async Task RememberUninterestingUrl(long userDataId, string url)
    {
        await repository.RememberUninterestingUrl(userDataId, url);
    }
    
    public async Task<long> CreateInitialUserDataForNewAccount(IdentityUser owner, DateOnly birthday)
    {
        var userData = new UserData
        {
            Owner = owner,
            Birthday = birthday
        };
        
        return await repository.AddAsync(userData);
    }

    public async Task ResetPreferencesInformation(UserData userData)
    {
        await repository.ResetPreferencesInformation(userData);
    }
}