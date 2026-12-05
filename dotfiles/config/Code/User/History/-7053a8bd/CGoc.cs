using Microsoft.AspNetCore.Identity;

namespace BlazorAprende.Infra;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {

        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // 1. Criar a Role "Fake" se ela não existir
        if (!await roleManager.RoleExistsAsync("Fake"))
        {
            await roleManager.CreateAsync(new IdentityRole("Fake"));
        }

        // 2. Criar um usuário de teste e atribuir a role "Fake"
        var user = await userManager.FindByNameAsync("admin_fake");
        if (user == null)
        {
            var newUser = new ApplicationUser { UserName = "admin_fake", Email = "fake@teste.com" };
            await userManager.CreateAsync(newUser, "Senha123!");
            await userManager.AddToRoleAsync(newUser, "Fake");
        }
    }
}