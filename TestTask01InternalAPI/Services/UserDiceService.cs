using TestTask01InternalAPI.DTOs;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;
using TestTask01InternalAPI.Repositories;

namespace TestTask01InternalAPI.Services;

public class UserDiceService(UserDiceRepository repository, UserDataService userDataService)
{
    public async Task<UserDice> GetByOwnerId(string ownerId)
    {
        var userDice = await repository.GetByOwnerId(ownerId);
        return userDice;
    }
    
    public async Task<int> Roll(long id)
    {
        var userDice = await repository.GetByIdAsync(id);
        
        const int cooldownMinutes = 1;
        if (userDice.LastModifiedAt.AddMinutes(cooldownMinutes) > DateTime.UtcNow)
            throw new CooldownStillInEffectException();

        var updatedUserDice = new UserDice()
        {
            Id = userDice.Id,
            Owner = userDice.Owner,
            Value = CalculateRandomDiceValue(),
            LastModifiedAt = DateTime.UtcNow
        };

        await repository.UpdateAsync(updatedUserDice);

        return updatedUserDice.Value;
    }
    
    public async Task<int> SetInitialDice(string ownerId)
    {
        var userData = await userDataService.GetByOwnerId(ownerId);
        
        var initialUserDice = new UserDice()
        {
            Owner = userData.Owner,
            Value = CalculateRandomDiceValue(),
            LastModifiedAt = DateTime.UtcNow
        };
        
        await repository.SetInitialDice(initialUserDice, userData);

        return initialUserDice.Value;
    }

    private int CalculateRandomDiceValue() => new Random().Next(1, 7);

    public static UserDiceResponseDto ToResponseDto(UserDice userDice) =>
        new()
        {
            Id = userDice.Id,
            Value = userDice.Value,
            LastModifiedAt = userDice.LastModifiedAt
        };
}