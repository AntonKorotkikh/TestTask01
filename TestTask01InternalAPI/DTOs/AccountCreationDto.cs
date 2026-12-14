namespace TestTask01InternalAPI.DTOs;

public class AccountCreationDto
{
    public required string UserName { get; init; }
    public required string Email { get; init; }
    public required string Password { get; init; }
    public required DateOnly Birthday { get; init; }
}