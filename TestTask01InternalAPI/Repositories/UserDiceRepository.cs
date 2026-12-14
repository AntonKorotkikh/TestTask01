using Microsoft.EntityFrameworkCore;
using TestTask01InternalAPI.Data;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;

namespace TestTask01InternalAPI.Repositories;

public class UserDiceRepository(TestTaskDbContext context) : Repository<UserDice>(context)
{
    public async Task UpdateAsync(UserDice userDiceUpdate)
    {
        var userDice = await context.UserDice.FindAsync(userDiceUpdate.Id)
            ?? throw new ItemNotFoundException<UserDice>();

        userDice.Value = userDiceUpdate.Value;
        userDice.LastModifiedAt = userDiceUpdate.LastModifiedAt;

        await context.SaveChangesAsync();
    }

    public async Task<UserDice> GetByOwnerId(string ownerId)
    {
        return await context.UserDice.FirstOrDefaultAsync(dice => dice.Owner.Id == ownerId)
               ?? throw new ItemNotFoundException<UserDice>();
    }
    
    public async Task SetInitialDice(UserDice userDice, UserData userData)
    {
        userData.Dice = userDice;
        
        await context.SaveChangesAsync();
    }
}