using Microsoft.Extensions.DependencyInjection.Extensions;
using ReleaseFlow.Api.Infrastructure;
using ReleaseFlow.Application;

namespace ReleaseFlow.Api;

public static class ReleaseApiHost
{
    public static WebApplication Build(WebApplicationBuilder builder)
    {
        builder.Services.TryAddSingleton<IReleaseRepository, InMemoryReleaseRepository>();
        builder.Services.AddTransient<ReleaseApplicationService>();
        builder.Services.AddOpenApi(ReleaseOpenApi.Configure);

        var app = builder.Build();
        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Test"))
        {
            app.MapOpenApi();
        }

        ReleaseEndpoints.Map(app.MapGroup("/releases"));
        return app;
    }
}
