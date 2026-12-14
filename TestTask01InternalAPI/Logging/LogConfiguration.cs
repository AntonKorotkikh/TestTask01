using Serilog;
using Serilog.Formatting.Compact;

namespace TestTask01InternalAPI.Logging;

public class LogConfiguration
{
    internal static Serilog.ILogger CreateLogger()
    {
        return new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
            .WriteTo.Console(
                outputTemplate: "[{UtcTimestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {Message:lj}{NewLine}{Exception}"
            )
            .WriteTo.File(Path.Combine(AppContext.BaseDirectory, "log.txt"),
                rollingInterval: RollingInterval.Month,
                rollOnFileSizeLimit: true,
                fileSizeLimitBytes: 8 * 1024 * 100,
                outputTemplate: "{UtcTimestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
            )
            .CreateLogger();
    }
}