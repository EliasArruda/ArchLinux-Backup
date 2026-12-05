namespace TesteAprende.Applications.DTOs;

public record RegisterDto
(
    string NomeCompleto,
    string Email,
    string Password,
    string ConfirmedPassword,
    DateTime DataDeNascimento,
    bool AceitarTermos
);


public record RegistroResponse
(
    string Message,
    bool EmailConfirmed
);