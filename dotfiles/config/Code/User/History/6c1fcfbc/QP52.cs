namespace Teste.Components.Pages.Models;

public sealed record Transaction(
    int Id,
    string Description,
    decimal Amount
);
