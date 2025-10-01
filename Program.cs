using System;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Net.Http.Headers;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;
using Serilog.Sinks.MSSqlServer.Sinks.MSSqlServer.Options;

namespace Portal
{
    public class Program
    {
        public static IConfiguration Configuration { get; } = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile(
                $"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json",
                optional: true, reloadOnChange: true)
            .Build();

        public static void Main(string[] args)
        {
            // ── Serilog setup as before ──
            string connectionString = Configuration.GetConnectionString("AuthDbContextConnection");
            ColumnOptions columnOptions = new ColumnOptions
            {
                AdditionalColumns = new Collection<SqlColumn>
                {
                    new SqlColumn("Username",    SqlDbType.VarChar),
                    new SqlColumn("SSRNumber",   SqlDbType.VarChar),
                    new SqlColumn("HostMachine", SqlDbType.VarChar)
                }
            };

            Log.Logger = new LoggerConfiguration()
                .Enrich.FromLogContext()
                .WriteTo.MSSqlServer(
                    connectionString,
                    sinkOptions: new SinkOptions { TableName = "EventLog" },
                    restrictedToMinimumLevel: LogEventLevel.Information,
                    columnOptions: columnOptions
                )
                .MinimumLevel.Override("Microsoft", LogEventLevel.Error)
                .CreateLogger();

            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    // 1️⃣ Register the response‐caching service
                    webBuilder.ConfigureServices(services =>
                    {
                        services.AddResponseCaching();
                    });

                    // 2️⃣ Configure the middleware pipeline
                    webBuilder.Configure(app =>
                    {
                        // ── Inject no‐cache headers on every response ──
                        app.Use(async (context, next) =>
                        {
                            // If you only want this on specific paths (e.g. /Account/Login, /signin-oidc), 
                            // you can check context.Request.Path here. For now it applies to all requests:
                            context.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate,proxy-revalidate";
                            context.Response.Headers["Pragma"] = "no-cache";
                            context.Response.Headers["Expires"] = "0";

                            await next();
                        });

                        // ── Then enable the response‐caching middleware ──
                        app.UseResponseCaching();

                        // ── Serve static files with a one‐week Cache‐Control header ──
                        app.UseStaticFiles(new StaticFileOptions
                        {
                            OnPrepareResponse = ctx =>
                            {
                                ctx.Context.Response.GetTypedHeaders().CacheControl =
                                    new CacheControlHeaderValue
                                    {
                                        Public = true,
                                        MaxAge = TimeSpan.FromDays(7)
                                    };
                            }
                        });
                    });

                    // 3️⃣ Finally hand off to your existing Startup for everything else
                    webBuilder.UseStartup<Startup>();
                })
                // Wire up Serilog
                .UseSerilog();
    }
}