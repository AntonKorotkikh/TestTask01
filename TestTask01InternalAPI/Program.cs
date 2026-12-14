using Serilog;
using TestTask01InternalAPI.Extensions;
using TestTask01InternalAPI.Logging;

namespace TestTask01InternalAPI;

public class Program
{
    public static void Main(string[] args)
    {
        Log.Logger = LogConfiguration.CreateLogger();
        Log.Information("Starting TestTask01InternalAPI");
        try
        {
            StartApp(args);
        }
        catch (Exception e)
        {
            Log.Fatal(e, "Unhandled exception");
            Environment.ExitCode = 1;
        }
        finally
        {
            Log.Information("Closing TestTask01InternalAPI");
            Log.CloseAndFlush();
        }
    }
    
    private static void StartApp(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.AddDatabaseService();
        builder.AddSecurity();
        builder.AddWebServices();
        builder.Services.AddSerilog();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
            app.MapOpenApi();

        app.UseHttpsRedirection();
        
        app.UseCors();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}