#flashcards/aspnet

AspNet Identity;;;Gerencia quem são seus usuarios e oque eles podem fazer
`Role`;;;Controla permissões por grupos
`Claim`;;; Controla atributos individuais
Algoritimo do Identity;;;PBKDF2 com HMAC-SHA256 para hash de senha
Funções do `UserManager<T>`;;;CreateAsync(),AddToRole(),GenerateToken(),FindByEmail()
Funções do `SignInManager<T>`;;; PasswordSignIn(),SignInOut,TwoFactor(),ExternalLogin()
Funções do `RoleManager<T>`;;;Create(),Delete(),Exists
`IUserStore / IRepositorioStore`;;;Abstração de Repositorio
`EF Core Store`;;; Implementação que grava no banco de dados
`IUserStore<T>`;;; É utilizado como abstração pelo `UserManager<T>` para acessa ao banco de dados
Responsabilidade `UserManager<T>`;;; Responsavel por: `( Criar, Buscar, Modificar e Validar )`
Responsabilidade `SignInManager<T>`;;; Responsavel pelo `acesso` e `autenticação`
Responsabilidade `SignInManager<T>`;;; Se utiliza `UserManager<T>` internamente
Responsabilidade `RoleManager<T>`;;; Responsavel por cuidar dos `perfils/grupo de acesso`
Instanciamento de IdentityUser;;; Necessario para criar classes customizadas para `Usuarios`.
Implementação concreta ao `IUserStore`;;; `AddEntityFrameworkStores<AppDbContext>`
.AddAuthorization(options => {});;; Metodo essencial para a aplicação de politicas no Identity, sendo: `Claim, Role e Compostats`