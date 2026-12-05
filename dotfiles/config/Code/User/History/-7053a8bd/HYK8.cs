using Microsoft.AspNetCore.Identity;

namespace BlazorAprende.Infra;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    }
}