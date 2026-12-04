using Domain.Entities;

namespace Infrastructure.Repositories.Interfaces;

public interface ISessaoLeituraRepository
{
    Task<List<SessaoLeitura>> GetByPeriodo(int usuarioId, DateTime inicio, DateTime fim);
    Task Create(SessaoLeitura sessao);
    Task SaveChangesAsync();
}
