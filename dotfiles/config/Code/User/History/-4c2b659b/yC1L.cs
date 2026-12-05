namespace TesteAprende.Model;

public class ApplicationUser
{
    // Para exibição na interface
    public string NomeCompleto { get; set; } = string.Empty;

    // Para validação de maioridade em politicas 
    public DateTime DataDeNascimento { get; set; }

    // CPF - adicionado como campo de negocio
    public string? CPF { get; set; }

    public string FotoPerfilUrl { get; set; }
}