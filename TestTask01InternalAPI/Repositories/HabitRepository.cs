using TestTask01InternalAPI.Data;
using TestTask01InternalAPI.Exceptions;
using TestTask01InternalAPI.Models;

namespace TestTask01InternalAPI.Repositories;

public class HabitRepository(TestTaskDbContext context) : Repository<Habit>(context)
{
    public async Task<long> AddAsync(Habit habit, UserData userData)
    {
        userData.Habits.Add(habit);
        await context.SaveChangesAsync();

        return habit.Id;
    }
    
    public async Task UpdateTitle(long habitId, string newTitle)
    {
        var habit = await context.Habits.FindAsync(habitId)
            ?? throw new ItemNotFoundException<Habit>();

        habit.Title = newTitle;

        await context.SaveChangesAsync();
    }
    
    public async Task AddDateFollowedOn(long habitId, DateOnly date)
    {
        var habit = await context.Habits.FindAsync(habitId)
            ?? throw new ItemNotFoundException<Habit>();

        habit.FollowedOn.Add(date);

        await context.SaveChangesAsync();
    }

    public async Task RemoveDateFollowedOn(long habitId, DateOnly date)
    {
        var habit = await context.Habits.FindAsync(habitId)
            ?? throw new ItemNotFoundException<Habit>();

        if (!habit.FollowedOn.Contains(date))
            throw new ItemNotFoundException<DateOnly>();
            
        habit.FollowedOn.Remove(date);

        await context.SaveChangesAsync();
    }
}