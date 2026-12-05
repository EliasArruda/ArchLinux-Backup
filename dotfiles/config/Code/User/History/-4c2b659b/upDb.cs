using Microsoft.AspNetCore.Identity;

namespace TesteAprende.Model;

public class ApplicationUser : IdentityUser<Guid>
{
    // Para exibição na interface
    public string NomeCompleto { get; set; } = string.Empty;

    // Para validação de maioridade em politicas 
    public DateTime DataDeNascimento { get; set; }

    // CPF - adicionado como campo de negocio
    public string? CPF { get; set; }

    // Foto do perfil armazenado como URL
    public string? FotoPerfilUrl { get; set; }

    // Flag: para que usuarios aceite termos
    public bool AceitouTermos { get; set; } = false;

    // Util para LGPD / GDPR
    public DateTime? DataAceitouTermos { get; set; }

}