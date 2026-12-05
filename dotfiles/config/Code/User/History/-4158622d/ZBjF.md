#flashcards/aspnet

AspNet Identity;;;Gerencia quem são seus usuarios e oque eles podem fazer
`Role`;;;Controla permissões por grupos
`Claim`;;; Controla atributos individuais
Algoritimo do Identity;;;PBKDF2 com HMAC-SHA256 para hash de senha
`UserManager<T>`;;;CreateAsync(),AddToRole(),GenerateToken(),FindByEmail()
`SignInManager<T>`;;; PasswordSignIn(),SignInOut,TwoFactor(),ExternalLogin()
`RoleManager<T>`;;;Create(),Delete(),Exists
`IUserStore / IRepositorioStore`;;;Abstração de Repositorio
`EF Core Store`;;; Implementação que grava no banco de dados
`IUserStore<T>`;;; É utilizado como abstração pelo `UserManager<T>` para acessa ao banco de dados
`UserManager<T>`;;; Responsavel por: `( Criar, Buscar, Modificar e Validar )`
`SignInManager<T>`;;; Responsavel pelo `acesso` e `autenticação`
`SignInManager<T>`;;; Se utiliza `UserManager<T>` internamente
`RoleManager<T>`;;; Responsavel por cuidar dos `perfils/grupo de acesso`
Instanciamento de IdentityUser;;; Necessario para criar classes customizadas para `Usuarios`.