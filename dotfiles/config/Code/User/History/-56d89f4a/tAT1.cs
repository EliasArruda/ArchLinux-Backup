using Microsoft.AspNetCore.Authentication.JwtBearer;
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
var jwtSettings = builder.Configuration.GetSection("jwtSettings");
var secretKey = jwtSettings[""] ?? throw new InvalidOperationException("JwtSettings:SecretKey not configured");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{

});

WebApplication app = builder.Build();
app.Run();
