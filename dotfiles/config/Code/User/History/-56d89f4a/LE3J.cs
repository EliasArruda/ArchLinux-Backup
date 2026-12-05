using Microsoft.EntityFrameworkCore;
using TesteAprende.Data;

WebApplicationBuilder builder = WebApplication.CreateSlimBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("AuthDb")
);
WebApplication app = builder.Build();
app.Run();