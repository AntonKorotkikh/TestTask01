using TestTask01InternalAPI.DTOs;
using TestTask01InternalAPI.Models;
using TestTask01InternalAPI.Repositories;

namespace TestTask01InternalAPI.Services;

public class HabitService(HabitRepository repository)
{
    public async Task<long> Add(Habit habit, UserData userData)
    {
        return await repository.AddAsync(habit, userData);
    }
    
    public async Task RemoveById(long id)
    {
        await repository.DeleteAsync(id);
    }
    
    public async Task UpdateTitle(long habitId, string newTitle)
    {
        await repository.UpdateTitle(habitId, newTitle);
    }
    
    public async Task AddDateFollowedOn(long habitId, DateOnly date)
    {
        await repository.AddDateFollowedOn(habitId, date);
    }
    
    public async Task RemoveDateFollowedOn(long habitId, DateOnly date)
    {
        await repository.RemoveDateFollowedOn(habitId, date);
    }

    public async Task<Habit> GetById(long id)
    {
        return await repository.GetByIdAsync(id);
    }

    public static HabitResponseDto ToResponseDto(Habit habit) =>
        new()
        {
            Id = habit.Id,
            Title = habit.Title,
            FollowedOn = habit.FollowedOn
        };
}