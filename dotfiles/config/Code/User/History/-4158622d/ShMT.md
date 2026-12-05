#flashcards/aspnet

UserManager<T> (Responsabilidade);;;Gerencia usuários (criar, buscar, validar, modificar)
UserManager<T> (Funções);;;CreateAsync(), AddToRole(), GenerateToken(), FindByEmail()
UserManager<T> (Usa o que?);;;IUserStore<T>

SignInManager<T> (Responsabilidade);;;Autenticação e controle de acesso
SignInManager<T> (Funções);;;PasswordSignIn(), SignOut(), TwoFactor(), ExternalLogin()
SignInManager<T> (Depende de);;;UserManager<T>

RoleManager<T> (Responsabilidade);;;Gerencia roles (grupos/perfis)
RoleManager<T> (Funções);;;Create(), Delete(), Exists()

IUserStore<T> (O que é);;;Abstração de persistência de usuários
IUserStore<T> (Usado por);;;UserManager<T>

EF Core Store (O que é);;;Implementação de persistência com banco de dados

Role (Função);;;Permissões por grupo
Claim (Função);;;Atributos individuais

ASP.NET Identity (Objetivo);;;Gerenciar usuários e permissões

Algoritimo do Identity (Hash);;;PBKDF2 com HMAC-SHA256

IdentityUser (Uso);;;Classe base para customização de usuários