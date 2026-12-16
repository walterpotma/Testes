var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => {
    var message = Environment.GetEnvironmentVariable("HEXON_MESSAGE");
    return Results.Json(new { app = "Hexon — .NET", trigger = "build automático via push", testedAt = "2026-12-16", run = 4, configured = !string.IsNullOrEmpty(message), message = message ?? "HEXON_MESSAGE não definida" });
});
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.Run();
