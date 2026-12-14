namespace TestTask01InternalAPI.DTOs;

public class UserTarotCardResponseDto
{
    public required long Id { get; init; }
    public required int Value { get; init; }
    public required DateTime LastModifiedAt { get; init; }
}