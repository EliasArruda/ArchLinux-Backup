WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents();
WebApplication app = builder.Build();
app.Run();