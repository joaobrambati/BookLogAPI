using Google.Apis.Auth;
using Infrastructure.Google.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Google.Implementations;

public class GoogleAuthService : IGoogleAuthService
{
    // Tolerância para diferença de relógio entre o servidor e o Google
    private static readonly TimeSpan ToleranciaRelogio = TimeSpan.FromMinutes(5);

    private readonly IConfiguration _configuration;
    private readonly ILogger<GoogleAuthService> _logger;

    public GoogleAuthService(IConfiguration configuration, ILogger<GoogleAuthService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<GoogleUsuarioInfo?> ValidarToken(string idToken)
    {
        // Client ID do OAuth do Google Cloud (não é segredo, fica no appsettings)
        var clientId = _configuration["Google:ClientId"];

        if (string.IsNullOrWhiteSpace(clientId))
            throw new InvalidOperationException("O Client ID do Google (Google:ClientId) não foi configurado.");

        try
        {
            // Confere a assinatura com as chaves públicas do Google, a validade
            // e se o token foi gerado para o nosso Client ID (audience)
            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = [clientId],
                IssuedAtClockTolerance = ToleranciaRelogio,
                ExpirationTimeClockTolerance = ToleranciaRelogio
            });

            return new GoogleUsuarioInfo(payload.Subject, payload.Email, payload.EmailVerified, payload.Name, payload.Picture);
        }
        catch (InvalidJwtException ex)
        {
            // Registra só o motivo (nunca o token)
            _logger.LogWarning("Token do Google recusado: {Motivo}", ex.Message);
            return null;
        }
    }
}
