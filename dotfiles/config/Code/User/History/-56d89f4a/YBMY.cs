using TesteAprende.Data;

WebApplicationBuilder builder = WebApplication.CreateSlimBuilder(args);
builder.Services.AddDbContext<AppDbContext>
WebApplication app = builder.Build();
app.Run();