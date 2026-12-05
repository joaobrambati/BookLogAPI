using Domain.Entities;

namespace Application.Services.Interfaces;

// Fila em memória dos e-mails a enviar. O cadastro só enfileira e responde na hora;
// quem envia é o EmailBoasVindasWorker, em segundo plano.
public interface IFilaEmail
{
    void EnfileirarBoasVindas(Usuario usuario);
    IAsyncEnumerable<Usuario> LerTodos(CancellationToken cancellationToken);
}
