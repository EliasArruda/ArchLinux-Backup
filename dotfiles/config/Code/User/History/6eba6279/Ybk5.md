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

Cada projeto referencia apenas as camadas abaixo dele. Isso cria um \*\*Fluxo Unidirecional\*\*
