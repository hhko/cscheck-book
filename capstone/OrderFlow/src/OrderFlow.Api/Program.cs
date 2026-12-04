var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Ok("ok"));

app.Run();

/// <summary>WebApplicationFactory&lt;Program&gt;가 진입점을 찾도록 공개한다.</summary>
public partial class Program;
