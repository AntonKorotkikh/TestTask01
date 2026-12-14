using Microsoft.EntityFrameworkCore;
using TestTask01InternalAPI.Data;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;

namespace TestTask01InternalAPI.Repositories;

public class UserTarotCardRepository(TestTaskDbContext context) : Repository<UserTarotCard>(context)
{
    public async Task UpdateAsync(UserTarotCard userTarotCardUpdate)
    {
        var userTarotCard = await context.UserTarotCards.FindAsync(userTarotCardUpdate.Id)
            ?? throw new ItemNotFoundException<UserTarotCard>();

        userTarotCard.Value = userTarotCardUpdate.Value;
        userTarotCard.LastModifiedAt = userTarotCardUpdate.LastModifiedAt;

        await context.SaveChangesAsync();
    }
    
    public async Task<UserTarotCard> GetByOwnerId(string ownerId)
    {
        return await context.UserTarotCards.FirstOrDefaultAsync(card => card.Owner.Id == ownerId)
               ?? throw new ItemNotFoundException<UserTarotCard>();
    }

    public async Task SetInitialCard(UserTarotCard userTarotCard, UserData userData)
    {
        userData.TarotCard = userTarotCard;
        
        await context.SaveChangesAsync();
    }
}