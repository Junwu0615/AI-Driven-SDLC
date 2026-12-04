using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ReleaseFlow.Api;

namespace ReleaseFlow.Tests;

internal sealed class KestrelTestHost : IAsyncDisposable
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);
    private readonly WebApplication app;

    private KestrelTestHost(WebApplication app)
    {
        this.app = app;
        Client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()), Timeout = Timeout };
    }

    public HttpClient Client { get; }

    public static async Task<KestrelTestHost> StartAsync(Action<IServiceCollection>? configure = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(ReleaseApiHost).Assembly.GetName().Name,
            EnvironmentName = "Test"
        });
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        builder.Logging.ClearProviders();
        configure?.Invoke(builder.Services);

        var app = ReleaseApiHost.Build(builder);
        try
        {
            using var deadline = new CancellationTokenSource(Timeout);
            await app.StartAsync(deadline.Token);
            return new KestrelTestHost(app);
        }
        catch
        {
            await app.DisposeAsync();
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        try
        {
            using var deadline = new CancellationTokenSource(Timeout);
            await app.StopAsync(deadline.Token);
        }
        finally
        {
            await app.DisposeAsync();
        }
    }
}
