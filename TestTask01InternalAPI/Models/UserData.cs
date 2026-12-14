using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TestTask01InternalAPI.Security;

namespace TestTask01InternalAPI.Models;

[Index(nameof(Id), IsUnique = true)]
public class UserData : IEntity, IUserOwnedResource
{
    public long Id { get; set; }
    public virtual required IdentityUser Owner { get; set; }

    public required DateOnly Birthday { get; set; }

    public virtual UserTarotCard? TarotCard { get; set; }
    public virtual UserDice? Dice { get; set; }

    public virtual List<Habit> Habits { get; set; } = [];
    public virtual List<Interest> Interests { get; set; } = [];
    public List<string> NewsUrlsMarkedUninteresting { get; set; } = [];
}