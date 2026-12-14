using Microsoft.AspNetCore.Identity;

namespace TestTask01InternalAPI.Models;

public interface IUserOwnedResource
{
    public IdentityUser Owner { get; set; }
}