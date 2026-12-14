using TestTask01InternalAPI.DTOs;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;
using TestTask01InternalAPI.Repositories;

namespace TestTask01InternalAPI.Services;

public class UserTarotCardService(UserTarotCardRepository repository, UserDataService userDataService)
{
    public async Task<UserTarotCard> GetByOwnerId(string ownerId)
    {
        return await repository.GetByOwnerId(ownerId);
    }

    public async Task<int> SetInitialCard(string ownerId)
    {
        var userData = await userDataService.GetByOwnerId(ownerId);
        
        var initialUserTarotCard = new UserTarotCard()
        {
            Owner = userData.Owner,
            Value = CalculateRandomCardValue(),
            LastModifiedAt = DateTime.UtcNow
        };
        
        await repository.SetInitialCard(initialUserTarotCard, userData);

        return initialUserTarotCard.Value;
    }
    
    public async Task<int> PickRandomCard(long id)
    {
        var userTarotCard = await repository.GetByIdAsync(id);

        const int cooldownHours = 24;
        if (userTarotCard.LastModifiedAt.AddHours(cooldownHours) > DateTime.UtcNow)
            throw new CooldownStillInEffectException();

        var updatedUserTarotCard = new UserTarotCard()
        {
            Id = userTarotCard.Id,
            Owner = userTarotCard.Owner,
            Value = CalculateRandomCardValue(),
            LastModifiedAt = DateTime.UtcNow
        };

        await repository.UpdateAsync(updatedUserTarotCard);

        return updatedUserTarotCard.Value;
    }

    private int CalculateRandomCardValue() => new Random().Next(1, 4);

    public static UserTarotCardResponseDto ToResponseDto(UserTarotCard userTarotCard) =>
        new()
        {
            Id = userTarotCard.Id,
            Value = userTarotCard.Value,
            LastModifiedAt = userTarotCard.LastModifiedAt
        };
}