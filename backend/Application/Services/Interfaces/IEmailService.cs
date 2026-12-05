using Domain.Entities;

namespace Application.Services.Interfaces;

public interface IEmailService
{
    Task EnviarBoasVindasAsync(Usuario usuario, CancellationToken cancellationToken = default);
}
