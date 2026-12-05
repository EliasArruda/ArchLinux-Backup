using Microsoft.EntityFrameworkCore;
using TesteAprende.Data;

WebApplicationBuilder builder = WebApplication.CreateSlimBuilder(args);

// Ef em Memoria
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("AuthDb")
);

// ═══════════════════════════════════════════════════════════════
// 4. AUTENTICAÇÃO JWT (para Web APIs)
// ═══════════════════════════════════════════════════════════════


WebApplication app = builder.Build();
app.Run();
