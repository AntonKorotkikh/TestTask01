using Microsoft.AspNetCore.Identity;
using TestTask01InternalAPI.DTOs;
using TestTask01InternalAPI.Models;
using TestTask01InternalAPI.Repositories;

namespace TestTask01InternalAPI.Services;

public class InterestService(InterestRepository repository, UserDataService userDataService)
{
    private const int LikePriorityAddend = 20;
    private const int DislikePriorityAddend = -20;

    public async Task<Interest> GetById(long id)
    {
        return await repository.GetByIdAsync(id);
    }

    public async Task<long> Add(Interest interest, UserData userData)
    {
        return await repository.AddAsync(interest, userData);
    }
    
    public async Task RemoveById(long id)
    {
        await repository.DeleteAsync(id);
    }
    
    public async Task<int> ProcessLikeAndGetNewPriority(long interestId)
    {
        var interest = await repository.GetByIdAsync(interestId);
        var newPriority = interest.Priority + LikePriorityAddend;
        
        return await repository.SetPriority(interestId, newPriority);
    }

    public async Task<int> ProcessDislikeAndGetNewPriority(long interestId, string url, string userId)
    {
        var userData = await userDataService.GetByOwnerId(userId);
        await userDataService.RememberUninterestingUrl(userData.Id, url);
        
        var interest = await repository.GetByIdAsync(interestId);
        var newPriority = interest.Priority + DislikePriorityAddend;
        
        return await repository.SetPriority(interestId, newPriority);
    }

    public static InterestResponseDto ToResponseDto(Interest interest) =>
        new()
        {
            Id = interest.Id,
            Title = interest.Title,
            Priority = interest.Priority
        };
}