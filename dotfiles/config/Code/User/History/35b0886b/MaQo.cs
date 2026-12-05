namespace Subscrify.Application.Common.Auth.Constants;

public class FormMessage
{
    public static string RequiredMessage(string input) => $"Campo {input} precisa ser preenchido";
    public const string NameError = "Maximo: 100 caracteres, Minimo: 4 caracteres";
    public const string EmailError = "Email precisa ser valido";
}