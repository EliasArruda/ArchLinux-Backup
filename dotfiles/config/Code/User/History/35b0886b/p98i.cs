namespace Subscrify.Application.Common.Auth.Constants;

public class FormMessage
{
    public string Required(string input) => $"Campo {input} precisa ser preenchido";
    public const string NameError = "Maximo: 100 caracteres, Minimo: 4 caracteres";
    public const string EmailError = "O campo precisa ser um email valido";
}