WebApplicationBuilder builder = WebApplication.CreateBuilder();
WebApplication app = builder.Build();
app.MapGet("/", () => "Hello World");

app.Run();