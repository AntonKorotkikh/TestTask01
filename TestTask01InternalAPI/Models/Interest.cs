using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace TestTask01InternalAPI.Models;

[Index(nameof(Id), IsUnique = true)]
public class Interest : IEntity, IUserOwnedResource
{
    public long Id { get; set; }
    public virtual required IdentityUser Owner { get; set; }

    public required string Title { get; set; }

    public const int DefaultPriority = 100;
    private const int MinPriority = 20;
    private const int MaxPriority = 500;
    public int Priority
    {
        get;
        set => field = Math.Clamp(value, MinPriority, MaxPriority);
    } = DefaultPriority;
}