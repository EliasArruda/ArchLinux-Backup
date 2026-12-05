## Clean Architeture

---

- **API**: Camada de apresentação (Controllers, Middlewares)
- **APPLICATION**: Camada de aplicação (Logica de negocio, DTOs)
- **DOMAIN**: Camada de Dominio ( Entidades, regras puras )
- **Infrastructure**: Camada Infra ( Banco de dados, repositorio, JWT )
  ![](../../../Excalidraw/FluxoHttp.svg)

###### Regras

**Controllers** nao tem logica, **Repository** não conhece `DTOs`, **Services** é o `Gerente` que orquestra tudo

---

## Referencias Entre Projetos

Cada projeto referencia apenas as camadas abaixo dele. Isso cria um **Fluxo Unidirecional**
```csproj
// TaskManager.API.csproj
<ProjectReference Include="../TaskManager.Application/TaskManager.Application.csproj" />
<ProjectReference Include="../TaskManager.Infrastructure/TaskManager.Infrastructure.csproj" />

// TaskManager.Application.csproj
<ProjectReference Include="../TaskManager.Domain/TaskManager.Domain.csproj" />

// TaskManager.Infrastructure.csproj
<ProjectReference Include="../TaskManager.Domain/TaskManager.Domain.csproj" />

// TaskManager.Domain.csproj
// → Não referencia nenhum outro projeto! É o núcleo puro.
```
---
## DTOs ( Data Transfer Object )
É um objeto simples cuja principal função é transportar dados entre camadas ou entre cliente e servidor. Ele não tem **[ Logica, Métodos de Negócios ]**, somente **Propriedades**.

- **Por que não retorna propriedade diretamente?**:
  - Problema: expoe dados sensiveis. Porque a **Entidade** retorna o banco todo o `DTOs` você `limita` e `define` oque pode ser retornado
```cs
[HttpPost()]
public async Task<ActionResult<User>> FindUser(UserDto dto) {
  var user = await _repository.GetByIdAsync(dto.Id);
  return OK(user); // Vulneravel: Muita coisa exposta sem necessidade
}
```
- **Perigos**:
  - Vazamentos de dados
  - Acoplamento: Sensivel a mudanças
  - Erros de serialização: EF Cria referencias circulares que explode o JSON
 --- 