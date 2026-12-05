#flashcards

Camada API;;; É a camada de requisições (Controllers, Middleware)
<!--SR:!2000-01-01,1,250!2026-04-21,3,250-->
Camada APPLICATION;;; É a camada da applicação ( Logica de negocios, DTOs, Services.... )
Camada Domain;;; É a camada de dominio ( Entidades, regras puras, sem interação com banco de dados )
<!--SR:!2000-01-01,1,250!2026-04-21,3,250-->
Camada Infrastructure;;; É a camada que cuida do `banco,auth,authorize...` ( Banco De Dados, JWT, Repository )
<!--SR:!2000-01-01,1,250!2026-04-21,3,250-->
Fluxo Http;;; HTTP Request -> Controller -> Validação DTO -> Service -> Repository -> Entity -> DTO -> HTTP Response
<!--SR:!2026-04-21,3,250!2000-01-01,1,250-->

