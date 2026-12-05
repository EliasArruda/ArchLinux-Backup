using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Subscrify.Infrastructure.Data;
using Subscrify.Infrastructure.Identity.Auth;

namespace Subscrify.Infrastructure.DependencyInjection;

public static class ServicesExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection _services)
    {
        _services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 8;
            options.Password.RequiredUniqueChars = 1;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.User.RequireUniqueEmail = true;

            options.SignIn.RequireConfirmedAccount = true;
            options.SignIn.RequireConfirmedEmail = true;

            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        const string tempDb =
            "Host=localhost;Username=subscrify_user;Password=subscrify_pass;Database=subscrify_db";

        _services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(tempDb);
        });

        return _services;
    }
}
