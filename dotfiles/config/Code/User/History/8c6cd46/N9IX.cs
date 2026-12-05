using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace TesteAprende.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
        UserManager<IdentityUser> _user,
        RoleManager<IdentityRole> _role
) : ControllerBase
{
    // Criar usuario
    [HttpPost("create")]
    public async Task<ActionResult> Create(string email, string password)
    {
        // Nao é passado o Password Aqui, Apenas a criação simples do ususario
        var user = new IdentityUser { UserName = email, Email = email };

        // CreateAsync( IdentityUser, Sua senha )
        var result = await _user.CreateAsync(user, password);

        // Verifica se a criação foi um sucesso
        if (!result.Succeeded)
            return BadRequest("Erro ao criar a conta"); // Ex: Senha fraca

        return Ok($"Usuario criado Id: {user.Id}");
    }

    // Buscar usuario
    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar(string email)
    {
        // Tres formas são fornecidas -- Utiliza a que estiver ao seu alcance
        var findEmail = await _user.FindByEmailAsync(email);
        // _user.FindByIdAsync()
        // _user.FindByNameAsync()

        if (findEmail is null)
            return NotFound("Usuario não existe");

        return Ok(new { findEmail.Id, findEmail.Email, findEmail.UserName });
    }

    // Verificar Senha
    [HttpPost("verificar-senha")]
    public async Task<IActionResult> Verificar(string email, string password)
    {
        var user = await _user.FindByEmailAsync(email);
        if (user is null)
            return NotFound("Usuario não encontrado");

        // CheckPasswordAsync: so verifica a senha, sem criar sessão
        var senhaCorreta = await _user.CheckPasswordAsync(user, password);
        return Ok(senhaCorreta ? "senha CORRETA" : "senha ERRADA");
    }

    // Mudar Senha
    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword(string email, string currentPassword, string newPassword)
    {
        var user = await _user.FindByEmailAsync(email);
        if (user is null)
            return NotFound();

        var result = await _user.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok("Senha alterada com sucesso");
    }

    // Deletando usuario
    [HttpDelete("delete")]
    public async Task<IActionResult> Delete(string email)
    {
        var user = await _user.FindByEmailAsync(email);
        if (user is null)
            return NotFound();

        var result = await _user.DeleteAsync(user);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        string message = $"Id: {user.Id} deletado";

        return Ok(new { message });
    }

    [HttpPost("create-role")]
    public async Task<IActionResult> CreateRole(string roleName)
    {
        if (await _role.RoleExistsAsync(roleName))
            return Conflict("Role existente");

        var result = await _role.CreateAsync(new IdentityRole(roleName));
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { RoleName = roleName, Created = DateTime.UtcNow.Date });
    }

    // Adicionando Role
    [HttpPost("add-role")]
    public async Task<IActionResult> AddRole(string email, string roleName)
    {
        var user = await _user.FindByEmailAsync(email);
        if (user is null)
            return BadRequest("Usuario nao encontrado");

        var result = await _user.AddToRoleAsync(user, roleName);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { UserId = user.Id, Role = roleName });
    }

    [HttpPost("tem-role")]
    public async Task<IActionResult> HasRole(string email, string roleName)
    {
        var user = await _user.FindByEmailAsync(email);
        if (user is null)
            return NotFound();

        bool result = await _user.IsInRoleAsync(user, roleName);
        if (result is not true)
            return Unauthorized("Usuario não tem a role necessaria para acesso");

        return Ok("Usuario Permitido");
    }
}