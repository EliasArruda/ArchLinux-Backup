namespace Teste.Components.Pages.Models;

public class User
{
    public required string Name { get; init; }
    public required string Email { get; init; }
    public string? Biography { get; set; }
    public decimal Balance { get; private set; }
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Balance += amount;
    }
}
