namespace TestTask01InternalAPI.DTOs;

public class HabitResponseDto
{
    public required long Id { get; init; }
    public required string Title { get; init; }
    public required List<DateOnly> FollowedOn { get; init; }
}