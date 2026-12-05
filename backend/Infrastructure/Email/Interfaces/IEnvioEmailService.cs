namespace Infrastructure.Email.Interfaces;

// Envio de e-mail "cru" (já com assunto e corpo prontos). Quem monta o conteúdo é o IEmailService (Application).
public interface IEnvioEmailService
{
    Task Enviar(string para, string assunto, string html, string texto, CancellationToken cancellationToken = default);
}
