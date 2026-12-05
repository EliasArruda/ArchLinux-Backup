## When?
O Poderoso `when` que nós permite fazer `Pattern Matching ( Correspodencia de Padrões )`, especificamente dentro de instruções `switch`


## Class Where T?
---
Um simples trecho como este pode ser tanto como dificil de entender
```cs
public class SimplesClass<T> : where T : class,new()
```
Esse simples trecho define uma `Regra Generica` sendo uma restrição para a sua classe `Generica`. Isso significa que nem tudo pode ser aceito pelo campo generico da **Classe**.

###### Regras Utilizadas
- `class`: T precisa ser um tipo de referencia `class` nao pode ser `struct` por exemplo
- `IUserForm`: Deve implementar essa **interface** predefinida
- `new()`: precisa ter um **construtor** sem parametros

![](../../../Excalidraw/WhereInCsharp.svg)