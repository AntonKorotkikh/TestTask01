using Microsoft.EntityFrameworkCore;
using TestTask01InternalAPI.Data;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;

namespace TestTask01InternalAPI.Repositories;

public class UserDataRepository(TestTaskDbContext context) : Repository<UserData>(context)
{
    public async Task<UserData> GetByOwnerId(string ownerId)
    {
        return await context.UserData.FirstOrDefaultAsync(data => data.Owner.Id == ownerId)
               ?? throw new ItemNotFoundException<UserData>();
    }
    
    public async Task UpdateBirthday(long userDataId, DateOnly newBirthday)
    {
        var userData = await context.UserData.FindAsync(userDataId)
            ?? throw new ItemNotFoundException<UserData>();

        userData.Birthday = newBirthday;

        await context.SaveChangesAsync();
    }

    public async Task RememberUninterestingUrl(long userDataId, string url)
    {
        var userData = await context.UserData.FindAsync(userDataId)
                       ?? throw new ItemNotFoundException<UserData>();

        userData.NewsUrlsMarkedUninteresting.Add(url);

        await context.SaveChangesAsync();
    }

    public async Task ResetPreferencesInformation(UserData userData)
    {
        userData.NewsUrlsMarkedUninteresting.Clear();
        foreach (var interest in userData.Interests)
            interest.Priority = Interest.DefaultPriority;

        await context.SaveChangesAsync();
    }
}