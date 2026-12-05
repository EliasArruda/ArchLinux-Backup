WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents();
WebApplication app = builder.Build();
app.MapRazorPages();
app.Run();