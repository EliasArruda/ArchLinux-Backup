namespace Subscrify.Application.Common.Auth.Constants;

public class FormMessage
{
    public string Required(string input) => $"Campo {input}";
    public const string FirstNameError = "Maximo: 100 caracteres, Minimo: 4 caracteres";
}