using Microsoft.AspNetCore.Identity;

namespace TestTask01InternalAPI.Exceptions;

public class IdentityUserCreationFailureException(IEnumerable<IdentityError> errors) : Exception
{
    public IEnumerable<IdentityError> Errors { get; } = errors;
}