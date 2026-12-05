namespace Infrastructure.Google.Interfaces;

// Dados da conta Google que vêm dentro do token validado
public record GoogleUsuarioInfo(string GoogleId, string Email, bool EmailVerificado, string? Nome, string? FotoUrl);

public interface IGoogleAuthService
{
    /// <summary>Valida o token do Google. Retorna null se o token for inválido, expirado ou não for do BookLog.</summary>
    Task<GoogleUsuarioInfo?> ValidarToken(string idToken);
}
