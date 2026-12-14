using TestTask01InternalAPI.Data;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;

namespace TestTask01InternalAPI.Repositories;

public class InterestRepository(TestTaskDbContext context) : Repository<Interest>(context)
{
    public async Task<long> AddAsync(Interest interest, UserData userData)
    {
        userData.Interests.Add(interest);
        await context.SaveChangesAsync();

        return interest.Id;
    }
    
    public async Task<int> SetPriority(long interestId, int newPriority)
    {
        var interest = await context.Interests.FindAsync(interestId)
            ?? throw new ItemNotFoundException<Interest>();

        interest.Priority = newPriority;

        await context.SaveChangesAsync();

        return interest.Priority;
    }
}