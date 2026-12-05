## Transient

Uma nova instancia e criada sempre que o serviço e solicitado

```txt
Solicitação 1 → instância A
Solicitação 2 → instância B
```

Utilize para serviços pequenos sem estado

---

## Scoped

Uma vez por requisição `HTTP`. Sendo diferente em `Blazor Server` vivendo durante o circuit do usuário

```txt
Usuário A → TransactionService A
Usuário B → TransactionService B
```

---

## Singleton

Um para todos os usuários
