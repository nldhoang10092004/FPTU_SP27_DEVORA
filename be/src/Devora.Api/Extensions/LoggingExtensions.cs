using Serilog;
using Serilog.Formatting.Compact;

namespace Devora.Api.Extensions;

public static class LoggingExtensions
{
    /// <summary>
    /// Structured logging to the console: readable text in Development, compact JSON elsewhere.
    /// Log levels come from the "Serilog" section of appsettings.
    /// </summary>
    public static IHostBuilder UseStructuredLogging(this IHostBuilder host)
    {
        return host.UseSerilog((context, loggerConfiguration) =>
        {
            loggerConfiguration
                .ReadFrom.Configuration(context.Configuration)
                .Enrich.FromLogContext();

            if (context.HostingEnvironment.IsDevelopment())
            {
                loggerConfiguration.WriteTo.Console();
            }
            else
            {
                loggerConfiguration.WriteTo.Console(new CompactJsonFormatter());
            }
        });
    }
}
