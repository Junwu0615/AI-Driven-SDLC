using ReleaseFlow.Api;

var app = ReleaseApiHost.Build(WebApplication.CreateBuilder(args));
app.Run();
