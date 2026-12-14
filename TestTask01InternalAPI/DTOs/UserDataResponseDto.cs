namespace TestTask01InternalAPI.DTOs;

public class UserDataResponseDto
{
    public required long Id { get; init; }
    public required DateOnly Birthday { get; init; }
    public required UserTarotCardResponseDto? TarotCard { get; init; }
    public required UserDiceResponseDto? Dice { get; init; }
    public required List<HabitResponseDto> Habits { get; init; }
    public required List<InterestResponseDto> Interests { get; init; }
    public required List<string> NewsUrlsMarkedUninteresting { get; init; }
}