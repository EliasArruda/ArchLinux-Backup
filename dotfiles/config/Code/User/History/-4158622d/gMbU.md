#flashcards/aspnet

Como funciona o ASP.NET Identity na prática?;;;Gerencia quem são os usuários e o que eles podem fazer
Qual o papel de uma Role no ASP.NET Identity?;;;Controla permissões por grupos
O que é uma Claim no ASP.NET Identity?;;;Controla atributos individuais
Qual algoritmo o ASP.NET Identity usa para hash de senha?;;;PBKDF2 com HMAC-SHA256
Quais são as principais funções do UserManager<T>?;;;CreateAsync(), AddToRole(), GenerateToken(), FindByEmail()
Quais são as principais funções do SignInManager<T>?;;;PasswordSignIn(), SignOut(), TwoFactor(), ExternalLogin()
Quais são as principais funções do RoleManager<T>?;;;Create(), Delete(), Exists()
Qual o papel do IUserStore?;;;Abstração de repositório
Como funciona o EF Core Store?;;;Implementação que grava no banco de dados
Como o UserManager<T> utiliza o IUserStore<T>?;;;Utiliza como abstração para acessar o banco de dados
Qual a responsabilidade do UserManager<T>?;;;Criar, buscar, modificar e validar usuários
Qual a responsabilidade do SignInManager<T>?;;;Gerenciar acesso e autenticação
Como o SignInManager<T> se relaciona com o UserManager<T>?;;;Utiliza o UserManager<T> internamente
Qual a responsabilidade do RoleManager<T>?;;;Gerenciar perfis e grupos de acesso
Por que criar uma classe baseada em IdentityUser?;;;Para customizar os dados do usuário