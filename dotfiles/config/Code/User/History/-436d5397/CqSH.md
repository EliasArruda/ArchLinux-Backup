# Modificadores

- **record**: E indicado para transportar dados

```cs
public sealed record TransactionResponse{}
```

---

- **public**: Pode ser acessado por outras partes da aplicação

```cs
public class Transaction {}
```

---

- **private**: So pode ser acessado dentro da classe que a contém

```cs
private class TransactionSummary {}
```

---

- **internal**: So pode ser acessada dentro do mesmo projeto

```cs
internal class PaymentService {}
```

---

- **sealed**: Impede que outra classe herde ela

```cs
public sealed class Transaction {}
```

---

- **abstract**: Serve como uma classe base e não pode ser criada diretamente

```cs
public abstract class Payment{}
```

---

- **partial**: Permite dividir a mesma classe entre arquivos

```cs
public partial class TransactionService {}
```

---

# Propriedades

- **init**: So pode ser modificado durante a criação

```cs
public string Email {get;init;} = string.Empty;

// Não é permitido:
user.Email = "outro@email.com";
```

---

- **required**: Obriga a preencher

```cs
public required string Username { get; init; }
```

---

- **readonly**: A variavel recebe seu valor na criação e não pode ser substituido depois:

```cs
private readonly List<Transaction> transactions = [];

// Não permitido:
transactions = [];
```
---

- **const**: Representa um valor fixo que não pode conter mudança, conhecido durante a compilação
```cs
private const int PageSize = 10;
```
