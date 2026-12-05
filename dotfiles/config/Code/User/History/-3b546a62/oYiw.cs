WebApplicationBuilder builder = WebApplication.CreateBuilder();
WebApplication app = builder.Build();

app.MapGet("/")
app.Run();