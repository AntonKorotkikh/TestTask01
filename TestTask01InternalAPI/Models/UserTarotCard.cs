using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TestTask01InternalAPI.Security;

namespace TestTask01InternalAPI.Models;

[Index(nameof(Id), IsUnique = true)]
public class UserTarotCard : IEntity, IUserOwnedResource
{
    public long Id { get; set; }
    public virtual required IdentityUser Owner { get; set; }
    
    public required int Value { get; set; }
    public required DateTime LastModifiedAt { get; set; }
}