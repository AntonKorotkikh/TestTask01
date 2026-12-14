using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TestTask01InternalAPI.Data;
using TestTask01InternalAPI.Repositories;
using TestTask01InternalAPI.Security;
using TestTask01InternalAPI.Services;

namespace TestTask01InternalAPI.Extensions;

public static class WebApplicationBuilderExtensions
{
    public static void AddWebServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        
        builder.Services.AddScoped<HabitRepository>();
        builder.Services.AddScoped<InterestRepository>();
        builder.Services.AddScoped<UserDataRepository>();
        builder.Services.AddScoped<UserDiceRepository>();
        builder.Services.AddScoped<UserTarotCardRepository>();
        
        builder.Services.AddScoped<AccountService>();
        builder.Services.AddScoped<HabitService>();
        builder.Services.AddScoped<InterestService>();
        builder.Services.AddScoped<UserDataService>();
        builder.Services.AddScoped<UserDiceService>();
        builder.Services.AddScoped<UserTarotCardService>();
    }

    public static void AddDatabaseService(this IHostApplicationBuilder builder)
    {
        var databasePath = Path.Combine(AppContext.BaseDirectory, "TestTask.db");
        var connectionString = builder.Configuration.GetConnectionString("TestTask") ?? $"Data Source={databasePath}";
        builder.Services.AddSqlite<TestTaskDbContext>(connectionString, optionsAction: options =>
            options.UseLazyLoadingProxies());
    }

    public static void AddSecurity(this IHostApplicationBuilder builder)
    {
        builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
            .AddEntityFrameworkStores<TestTaskDbContext>();
        
        builder.Services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("SameAccountPolicy", policy =>
                policy.Requirements.Add(new SameAccountRequirement()));

        builder.Services.AddSingleton<IAuthorizationHandler, UserOwnedResourceAuthorizationHandler>();
        
        builder.Services.Configure<IdentityOptions>(options =>
        {
            // Lockout settings
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
            options.Lockout.MaxFailedAccessAttempts = 5;

            // User settings
            options.User.RequireUniqueEmail = true;

            options.SignIn.RequireConfirmedEmail = false;
        });
        
        builder.Services.ConfigureApplicationCookie(options =>
        {
            // Cookie settings
            options.Cookie.HttpOnly = true;
            options.ExpireTimeSpan = TimeSpan.FromDays(3);

            options.LoginPath = "/api/Account/login";
            //options.AccessDeniedPath = "/api/Account/AccessDenied";
            options.SlidingExpiration = true;
        });

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
    }
}