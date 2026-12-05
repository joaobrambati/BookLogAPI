using Infrastructure.Email.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Resend;

namespace Infrastructure.Email.Implementations;

public class ResendEnvioEmailService : IEnvioEmailService
{
    private readonly IResend _resend;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _environment;

    public ResendEnvioEmailService(IResend resend, IConfiguration configuration, IHostEnvironment environment)
    {
        _resend = resend;
        _configuration = configuration;
        _environment = environment;
    }

    public async Task Enviar(string para, string assunto, string html, string texto, CancellationToken cancellationToken = default)
    {
        // A chave fica no user-secrets (Resend:ApiToken), nunca no appsettings
        if (string.IsNullOrWhiteSpace(_configuration["Resend:ApiToken"]))
            throw new InvalidOperationException("A chave do Resend (Resend:ApiToken) não foi configurada. Configure no user-secrets.");

        var remetente = _configuration["Email:From"]
            ?? throw new InvalidOperationException("O remetente (Email:From) não foi configurado.");

        // Só em desenvolvimento: manda todo e-mail para um endereço fixo (Email:RedirecionarPara, no user-secrets).
        // Assim dá para testar com qualquer e-mail de cadastro, já que o Resend em modo de teste
        // só entrega para o e-mail da própria conta.
        var redirecionarPara = _configuration["Email:RedirecionarPara"];

        if (_environment.IsDevelopment() && !string.IsNullOrWhiteSpace(redirecionarPara))
            para = redirecionarPara;

        var mensagem = new EmailMessage
        {
            From = remetente,
            To = para,
            Subject = assunto,
            HtmlBody = html,
            TextBody = texto
        };

        await _resend.EmailSendAsync(mensagem, cancellationToken);
    }
}
