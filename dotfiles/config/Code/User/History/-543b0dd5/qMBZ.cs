using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Subscrify.Infrastructure.Data;
using Subscrify.Infrastructure.Identity.Entities;
using Subscrify.Infrastructure.Identity.Security;
using Subscrify.Infrastructure.Repository;

namespace Subscrify.Infrastructure.DependencyInjection;

public static class ServicesExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection _services)
    {
        _services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            // Password
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 8;
            options.Password.RequiredUniqueChars = 1;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;

            // User
            options.User.RequireUniqueEmail = true;

            // Security
            options.SignIn.RequireConfirmedEmail = true;

            // Lockout
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);
            options.Lockout.MaxFailedAccessAttempts = 5;
        }).AddRoles<ApplicationRole>()
        .AddDefaultTokenProviders()
        .AddEntityFrameworkStores<AppDbContext>();

        _services.ConfigureApplicationCookie(options =>
        {
            options.AccessDeniedPath = "/404";
            options.LoginPath = "/auth/login";
        });


        // DbTeste
        _services.AddDbContext<AppDbContext>(options =>
        {
            options.UseInMemoryDatabase("AuthDb");
        });


        _services.AddAuthentication(IdentityConstants.ApplicationScheme);
        _services.AddAuthorization();
        _services.AddCascadingAuthenticationState();
        _services.AddScoped<IAuthRepository, AuthRepository>();
        _services.AddScoped<AuthenticationStateProvider, HttpContextAuthenticationProvider>();
        return _services;
    }
}
