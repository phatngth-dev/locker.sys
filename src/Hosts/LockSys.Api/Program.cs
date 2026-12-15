using LockSys.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddServiceDefaults();
var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "LockSys.Api" }));
app.Run();
