## O que é o Asp.Net Identity?
---

É o sistema de associação `membership` **oficial da Microsoft**. Resolve os problemas mais criticos e recorrentes do desenvolvimento de software: `gerenciar quem são seus usuarios e oque eles podem fazer`.

Em vez de implementar do zero toda a logica de:
- Salvar senhas com segurança (hashing + salt)
- Bloquear usuários após multiplas tentativas de login
- Gerar tokens para confirmar `e-mail` ou redefinir `senha`
- Controlar permissões por grupos `(role)` ou atributos individuais `(claim)`

`Identity` já faz tudo isso por você.

---
## Arquitetura Interna ( `Como tudo se conecta` )
Tudo se conecta por base de `3 Pilares`
- **UserManager< T >**: `( CreateAsync, FindByEmail, GenerateToken, AddToRole )`
- **SignInManager< T >**: `( PasswordSignIn , SignOutAsync, TwoFactor, ExternalLogin )`
- **RoleManager< T >**: `( Create, Delete, Exists )`

![](../../../Excalidraw/AspNetIdentity.svg)

###### Detalhando conceitos
- **UserManager< T >**: É o `Gerente de Usuarios`. Se tornando responsável e essencial na aplicação por: `( Criar, Buscar, Modificar e validar )`, nunca acessa diretamente o **banco de dados**. Se utiliza **IUserStore** como abstração.
- **SignInManager< T >**: Responsável pelo `acesso` e `autenticação`. Utiliza o `UserManager` internamente.
- **RoleManager< T >**: Gerencia os `perfils/grupo de acesso`. Sendo praticamente um nome `( ex: "Admin" )` que pode ser atribuido a um usuario.
---
### Tabela Gerada no `( Banco de Dados )`
Assim que o `migrations` rodar. O `Identity` irá criar automaticamente

| Tabela             | Conceito                                                  |
| ------------------ | --------------------------------------------------------- |
| `AspNetUsers`      | Dados do usuario: **( email, senha hash, lockout, etc )** |
| `AspNetRoles`      | Perfis de acesso: **( Admin, Gerente, etc )**             |
| `AspNetUserRoles`  | Relação muitos-para-muitos entre usuários e roles         |
| `AspNetUserClaims` | Claims **individuais** para cada usuários                 |
| `AspNetRoleClaims` | Claims que pertencem a um role inteiro                    |
| `AspNetUserTokens` | Tokens gerados para usuários: **(ex: 2FA, reset senha)**  |
| `AspNetUserLogins` | Provedores externos: **( Google, Facebook, OAuth )**      |

---
## Classe customizada
Uma `classe customizada` com `Identity` é simples. Apenas tem que acontecer o instaciamento de `IdentityUser` para usuarios ou, `IdentityRole` para `perfis/grupo de acesso`

```cs
// Guid para ID
public class ApplicationUser : IdentityUser<Guid>
{
    // Para exibição na interface
    public string NomeCompleto { get; set; } = string.Empty;

    // Para validação de maioridade em politicas 
    public DateTime DataDeNascimento { get; set; }

    // CPF - adicionado como campo de negocio
    public string? CPF { get; set; }

    // Foto do perfil armazenado como URL
    public string? FotoPerfilUrl { get; set; }

    // Flag: para que usuarios aceite termos
    public bool AceitouTermos { get; set; } = false;

    // Util para LGPD / GDPR
    public DateTime? DataAceitouTermos { get; set; }

}
```
---
## Configurando o DbContext
```cs
// Herdamos de: IdentityDbContext<ApplicationUser>
// Porque isso adiciona automaticamente todos os 
// DbSet<>
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    // DbSet das suas entidades de negocios
    // DbSet<Produtos> Produtos {get;set;}
    // DbSet<Pedidos> Pedidos {get;set;}
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Obrigatorio: Chama o "base" para que o identity
        // Configure as suas tabelas, indices e relacionamentos 
        // corretamente
        base.OnModelCreating(builder);
        
        // ---- Customização Identity ---
        // builder.Entity<ApplicationUser>().ToTable("User");
        // builder.Entity<IdentityRole>().ToTable("Roles");
        
        builder.Entity<ApplicationUser>()
            .HasIndex(u => u.CPF)
            .IsUnique()
            .HasFilter("[CPF] IS NOT NULL"); // índice parcial: ignora NULLs

        // Configurar tamanho máximo de campos (evita colunas NVARCHAR(MAX))
        builder.Entity<ApplicationUser>()
            .Property(u => u.NomeCompleto)
            .HasMaxLength(150);

        builder.Entity<ApplicationUser>()
            .Property(u => u.CPF)
            .HasMaxLength(14); // "000.000.000-00"
    }
}
```
---
## Configuração completa no ( `Program.cs` )

```cs
// ASP.NET Core Identity
builder.Services.AddEntity<ApplicationUser, IdentityRole>(options => {
    
    // Politicas de Senhas
    options.Password.RequireDigit = true; // Necessita de 1 digito
    options.Pasword.RequireLowerCase = true; // Necessita de 1 caractere minusculo
    options.Password.RequireUppercase = true; // Necessitad de 1 caractere maiusculo
    options.Password.RequireNonAlphanumeric = true; // Exige 1 caractere especial
    options.Password.RequiredLength = 8; // Caractere minimo
    options.Password.RequiredUniqueChars = 4; // Minimo de 4 caracteres distintos

    // Politicas de bloqueio
    options.Lockout.MaxFailedAccessAttempts = 5; // Bloqueio após 5 tentativas
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15)
    options.Lockou.AllowedForNewUsers = true; // Aplica lockout a novos usuarios

    //Politicas de usuario
    options.User.RequireUniqueEmail = true; // Dois usuarios não podem ter o mesmo nome

    // Politicas de Login
    options.SignIn.RequireConfirmedEmail = true;
})
// Informa ao identity qual é o nosso contexto no banco de dados
// Qual implementação concreta do IUserStore<> deve ser usada
.AddEntityFrameworkStores<AppDbContext>();
// Registra os gerados de token padrão
.AddDefaultTokenProviders();
```
---
## Autorização
```cs
builder.Services.AddAuthorization(options => {

    // Politicas baseadas em ROLE
    options.AddPolicy("ApenasAdmin", policy => 
    policy.RequireRole("Admin")); // Politica so aceita com a ROLE (ADMIN)
    
    // Politicas baseadas em Claim:
    // Usuario precisa ter a CLAIM: (DEPARTAMENTO)
    // Com o valor: (RH)
    optins.AddPolicy("Acesso RH", policy =>
    policy.RequireClaim("Departamento", "RH"));
    
    // Politica Composta:
    // Precisa ter o e-mail autenticado
    options.AddPolicy("EmailConfirmado", policy => 
    policy.RequireAuthenticatedUser().RequireClaim("email_verified", "true"))
})
```
---
## Métodos do Identity

###### CreateAsync()
É o método fornecido pelo **Identity** para a criação de usuários
```cs
public async Task<IActionResult> Create(string email, string senha)
{
    // Inicializado de propriedades do Identity
    // Boas Praticas: Username e o email sao os mesmos
    // Segurança: Nao se define senha nesse campo
    var user = new IdentityUser {Username = email, Email = email}
    
    // Metodo para que ocorra a criação do usuario no banco de dados
    // Senha e passada para que o HASH funcione
    // Hash: PBKDF2 & HMAC-SHA256
    var result = await _user.CreateAsync(user, password);
    
    // Verifica se ocorreu problemas na criação do usuario
    if(!result.Succeded)
        return BadRequest() // Erros: Senha fraca, Problemas de conflito e etc...
}
```
---
###### FindBy...()
Quando se reconhece métodos ligados ao **Identity** como `FindBy...()`, isso são formas que o **Identity** nós fornece para a realização da **busca de dados no database**
```cs
public async Task<IActionResul> Buscar(string email)
{
    // Tres formas são fornecidas -- Utiliza a que estiver ao seu alcance
    var findEmail = await _user.FindByEmailAsync(email);
    // _user.FindByIdAsync()
    // _user.FindByNameAsync()

    if (findEmail is null)
        return NotFound("Usuario não existe");

    return Ok(new { findEmail.Id, findEmail.Email, findEmail.UserName });
}
```
---
###### CheckPasswordAsync()
Uma demonstração simples de como validar o `password` sem criar sessao alguma
```cs
public async Task<IActionResult> Check(string email, string password)
{
    // Encontrar o usuario
    var user = await _user.FindByEmailAsync(email);
    if(user is null)
        return BadRequest();

    // Fazer a validacao da senha
    var passwordVerified = _user.CheckPasswordAsync(user, password);
    return Ok(passwordVerified ? "Senha CORRETA":"Senha Errada");b
}
```
---
###### ChangePasswordAsync()
Esse método facilita a troca de senha no **Banco de Dados**
```cs
public asyn Task<IActionResult> ChangePassword(string email, string currentPassword, string newPassword) {
    // Encontrado o usuario
    var user = await _user.FindByEmail(email);
    if(user is null)
        return NotFound();
        
    var result = await _user.ChangePasswordAsync(user, currentPassword,newPassword);

    if(!result.Succeded)
        return BadRequest(result.Error);
    
    return Ok("Senha Alterada");
}
```
---
###### Delete()
Uma forma simples de deletar uma conta do banco de dados, porem sendo necessario o `Email ou Id` como parametro de busca
```cs
public async Task<IActionResul> Delete(string email)
{
    var user = await _user.FindByEmailAsync(email);
    if(user is null)
        return NotFound();

    var result = await _user.Delete(user);
    if(!result.Succeded)
        return BadRequest(result.Error);
    
    return Ok(new {Id_deleted: user.Id})
}
```
---
###### CreateAsync(new IdentityRole()) `Para ROLE`
Antes de se utilizar `Role` precisamos criar ela, e para isso é algo bem simples
```cs
public async Task<IActionResult> CreateRole(string roleName)
{
    if(await _role.RoleExistsAsync(rolename))
        return Conflict();
    
    var result = await _role.CreateAsync(new IdentityRole(roleName));
    if(!result.Succeded)
        return BadRequest(result.Error);
    
    return Ok(new {RoleName = roleName, CreatedAt = DateTime.UtcNow.Date});
}
```
----
###### AddToRoleAsync()
Assim que o `role` estive visivel no **banco de dados** e pronto para uso.Podemos definir `roles` aos nossos `usuarios`
```cs
public async Task<IActionResult> AddRoleUser(string email, string roleName)
{
    var user = await _user.FindByEmailAsync(email);
    if(user is null)
        return NotFound();
    
    var result = await _role.AddToRoleAsync(user, roleName);
    if(!result.Succeded)
        return BadRequest(result.Error);
    
    return Ok(new {UserId = user.Id, RoleUserId = roleName});
}
```