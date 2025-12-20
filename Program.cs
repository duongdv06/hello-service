var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from hello-service 🚀");

app.MapGet("/health", () => Results.Ok("ok"));

app.Run();