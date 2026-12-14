using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TestTask01InternalAPI.Security;

namespace TestTask01InternalAPI.Models;

[Index(nameof(Id), IsUnique = true)]
public class Habit : IEntity, IUserOwnedResource
{
    public long Id { get; set; }
    public virtual required IdentityUser Owner { get; set; }
    
    public required string Title { get; set; }

    public List<DateOnly> FollowedOn { get; set; } = [];
}