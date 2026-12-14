using Microsoft.AspNetCore.Authorization;

namespace TestTask01InternalAPI.Security;

public class SameAccountRequirement : IAuthorizationRequirement
{
}