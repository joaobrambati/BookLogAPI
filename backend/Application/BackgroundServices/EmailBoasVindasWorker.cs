using Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Application.BackgroundServices;

// Envia em segundo plano os e-mails de boas-vindas enfileirados no cadastro.
// Uma falha aqui só vai para o log: o cadastro já respondeu e não é afetado.
public class EmailBoasVindasWorker : BackgroundService
{
    private readonly IFilaEmail _fila;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailBoasVindasWorker> _logger;

    public EmailBoasVindasWorker(IFilaEmail fila, IServiceScopeFactory scopeFactory, ILogger<EmailBoasVindasWorker> logger)
    {
        _fila = fila;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var usuario in _fila.LerTodos(stoppingToken))
            {
                try
                {
                    // O cliente do Resend é "scoped": cria um escopo para cada envio
                    using var scope = _scopeFactory.CreateScope();
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                    await emailService.EnviarBoasVindasAsync(usuario, stoppingToken);

                    _logger.LogInformation("E-mail de boas-vindas enviado para o usuário {UsuarioId}.", usuario.Id);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "Falha ao enviar o e-mail de boas-vindas para o usuário {UsuarioId}.", usuario.Id);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // A API está desligando
        }
    }
}
