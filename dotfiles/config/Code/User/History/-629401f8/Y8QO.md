## Prerenderização

Na `Prerenderização`, o servidor consegue **gerar o HTML antes de o `Blazor` ficar interativo**

```txt
Prerenderização
      ↓
busca Produto 20
      ↓
Produto = resultado
      ↓
começa modo interativo
      ↓
estado anterior não é reaproveitado
      ↓
busca Produto 20 novamente ❌
```

---

## [StreamRendering]

Uma forma de não precisar esperar tudo ficar pronto para começar a renderizar a pagina. Utilizando esse atributo podemos seguir o progresso de carregamento da pagina

---

## [PersistentState]

Preserva o **estado** na transição da **prerenderização** para o **componente interativo**

```txt
Prerenderização
      ↓
busca Produto 20 UMA VEZ
      ↓
[PersistentState] preserva o resultado
      ↓
começa modo interativo
      ↓
Produto já existe ✅
```

- **Exemplo**:
