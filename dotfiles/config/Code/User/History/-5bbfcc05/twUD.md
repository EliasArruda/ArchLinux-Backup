#flashcards

Camada API;;; É a camada de requisições (Controllers, Middleware)
Camada APPLICATION;;; É a camada da applicação ( Logica de negocios, DTOs, Services.... )
Camada Domain;;; É a camada de dominio ( Entidades, regras puras, sem interação com banco de dados )
Camada Infrastructure;;; É a camada que cuida do `banco,auth,authorize...` ( Banco De Dados, JWT, Repository )
Fluxo Http;;; HTTP Request -> Controller -> Validação DTO -> Service -> Repository -> Entity -> DTO -> HTTP Response
DTOs;;; Sua principal função é transportar **Dados** entre **Camadas** ou entre **Servidor** & **Cliente**