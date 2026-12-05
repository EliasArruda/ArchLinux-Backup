using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TesteAprende.Data;

WebApplicationBuilder builder = WebApplication.CreateSlimBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

// Ef em Memoria
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("AuthDb")
);

// ═══════════════════════════════════════════════════════════════
// 4. AUTENTICAÇÃO JWT (para Web APIs)
// APENAS PARA FUNCIONAR OS CONCEITOS
// ═══════════════════════════════════════════════════════════════
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["JwtSettings:SecretKey"] ?? throw new InvalidOperationException("JwtSettings:SecretKey not configured");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // Verifica se o token foi emitido pela SUA applicação
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],

        // ValidateAudience: verifica se o token é destinado a sua aplicação
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"], // Meus clientes

        // ValidateLifetime: rejeita tokens expirados
        ValidateLifetime = true,

        // Diferença de horarios entre servidores
        ClockSkew = TimeSpan.Zero,

        // ValidateIssuerSigningKey
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});


// ═══════════════════════════════════════════════════════════════
// 5. AUTORIZAÇÃO — Políticas customizadas
// ═══════════════════════════════════════════════════════════════
builder.Services.AddAuthorization(options =>
{
    // Politicas baseadas em ROLE
    options.AddPolicy("ApenasAdmin", policy =>
    policy.RequireRole("Admin")); // Politica somente aceita por ROLE (ADMIN)

    // Politicas baseadas em Claim
    options.AddPolicy("AcessoRH", policy =>
    policy.RequireClaim("Departamento", "RH"));
});

WebApplication app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseSwagger();
app.UseSwaggerUI();
app.Run();
