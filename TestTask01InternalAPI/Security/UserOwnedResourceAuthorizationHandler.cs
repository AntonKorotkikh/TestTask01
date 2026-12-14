using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using TestTask01InternalAPI.Models;

namespace TestTask01InternalAPI.Security;

public class UserOwnedResourceAuthorizationHandler : AuthorizationHandler<SameAccountRequirement, IUserOwnedResource>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, SameAccountRequirement requirement, IUserOwnedResource resource)
    {
        var userIdFromClaimInContext = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (userIdFromClaimInContext == resource.Owner.Id
            && !string.IsNullOrEmpty(userIdFromClaimInContext)
            && !string.IsNullOrEmpty(resource.Owner.Id))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}