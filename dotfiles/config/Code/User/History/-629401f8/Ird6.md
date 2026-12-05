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
