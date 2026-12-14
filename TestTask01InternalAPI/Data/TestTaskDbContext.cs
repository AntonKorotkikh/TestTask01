using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TestTask01InternalAPI.Models;

namespace TestTask01InternalAPI.Data;

public class TestTaskDbContext(DbContextOptions<TestTaskDbContext> options) : IdentityDbContext(options)
{
    public DbSet<UserData> UserData { get; set; }
    public DbSet<Habit> Habits { get; set; }
    public DbSet<Interest> Interests { get; set; }
    public DbSet<UserDice> UserDice { get; set; }
    public DbSet<UserTarotCard> UserTarotCards { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<IdentityUser>().Property(user => user.UserName).IsRequired();
        builder.Entity<IdentityUser>().Property(user => user.Email).IsRequired();

        ConfigureCascadeDelete(builder);
    }

    private void ConfigureCascadeDelete(ModelBuilder builder)
    {
        var entityTypes = builder.Model.GetEntityTypes();
        foreach (var entityType in entityTypes)
        {
            var entityClrType = entityType.ClrType;
            if (!entityClrType.GetInterfaces().Contains(typeof(IUserOwnedResource)))
                continue;

            builder.Entity(entityClrType)
                .HasOne(typeof(IdentityUser), "Owner")
                .WithMany()
                .HasForeignKey("OwnerId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}