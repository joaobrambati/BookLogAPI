using System.Threading.Channels;
using Application.Services.Interfaces;
using Domain.Entities;

namespace Application.Services.Implementations;

public class FilaEmail : IFilaEmail
{
    private readonly Channel<Usuario> _canal = Channel.CreateUnbounded<Usuario>(new UnboundedChannelOptions { SingleReader = true });

    public void EnfileirarBoasVindas(Usuario usuario)
        => _canal.Writer.TryWrite(usuario);

    public IAsyncEnumerable<Usuario> LerTodos(CancellationToken cancellationToken)
        => _canal.Reader.ReadAllAsync(cancellationToken);
}
