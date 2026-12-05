namespace TesteAprende.Model;

public class ApplicationUser
{
    // Para exibição na interface
    public string NomeCompleto { get; set; } = string.Empty;

    // Para validação de maioridade em politicas 
    public DateTime DataDeNascimento { get; set; }

    public string?
}