using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using Microsoft.Extensions.FileProviders;
using Serilog;
using Serilog.Events;

namespace EBS.Gateway;

public class Program
{
    public async static Task<int> Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
#if DEBUG
            .MinimumLevel.Debug()
#else
            .MinimumLevel.Information()
#endif
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Async(c => c.File("Logs/logs.txt"))
            .WriteTo.Async(c => c.Console())
            .CreateLogger();

        try
        {
            Log.Information("Starting EBS.Gateway.HttpApi.Host.");
            var builder = WebApplication.CreateBuilder(args);
            builder.Host.AddAppSettingsSecretsJson()
                .UseAutofac()
                .UseSerilog();
            await builder.AddApplicationAsync<GatewayHttpApiHostModule>();
            var app = builder.Build();

            // Ensure /libs is available. Prefer serving from the GeoDirectory host folder, and
            // if needed copy files into this project's wwwroot/libs as a fallback.
            try
            {
                var libsRelative = Path.Combine("..", "..", "modules", "EBS.GeoDirectory", "host", "EBS.GeoDirectory.AuthServer", "wwwroot", "libs");
                var libsPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, libsRelative));

                var targetLibs = Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "libs");

                if (Directory.Exists(libsPath))
                {
                    // If target doesn't exist or is empty, copy files so static middleware can serve them reliably
                    try
                    {
                        if (!Directory.Exists(targetLibs) || Directory.GetFiles(targetLibs, "*", SearchOption.AllDirectories).Length == 0)
                        {
                            Directory.CreateDirectory(targetLibs);
                            // Recursive copy
                            void CopyDir(string src, string dst)
                            {
                                foreach (var dir in Directory.GetDirectories(src))
                                {
                                    var name = Path.GetFileName(dir);
                                    var destDir = Path.Combine(dst, name);
                                    Directory.CreateDirectory(destDir);
                                    CopyDir(dir, destDir);
                                }
                                foreach (var file in Directory.GetFiles(src))
                                {
                                    var destFile = Path.Combine(dst, Path.GetFileName(file));
                                    File.Copy(file, destFile, true);
                                }
                            }

                            CopyDir(libsPath, targetLibs);
                        }
                    }
                    catch
                    {
                        // Ignore copy errors - still try to serve directly
                    }

                    // Serve the files from the copied location (or original) at /libs
                    var servePath = Directory.Exists(targetLibs) ? targetLibs : libsPath;
                    app.UseStaticFiles(new StaticFileOptions
                    {
                        FileProvider = new PhysicalFileProvider(servePath),
                        RequestPath = "/libs"
                    });
                }
            }
            catch
            {
                // Ignore - best-effort only
            }

            await app.InitializeApplicationAsync();
            await app.RunAsync();
            return 0;
        }
        catch (Exception ex)
        {
            if (ex is HostAbortedException)
            {
                throw;
            }

            Log.Fatal(ex, "Host terminated unexpectedly!");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
