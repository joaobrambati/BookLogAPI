using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Implementations;

public class SessaoLeituraRepository : ISessaoLeituraRepository
{
    private readonly AppDbContext _context;

    public SessaoLeituraRepository(AppDbContext context)
    {
        _context = context;
    }

    // Traz o livro junto para mostrar o nome no resumo
    public async Task<List<SessaoLeitura>> GetByPeriodo(int usuarioId, DateTime inicio, DateTime fim)
        => await _context.SessoesLeitura
            .Include(s => s.Livro)
            .Where(s => s.UsuarioId == usuarioId && s.DataLeitura >= inicio && s.DataLeitura < fim)
            .ToListAsync();

    public async Task Create(SessaoLeitura sessao)
        => await _context.SessoesLeitura.AddAsync(sessao);

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();

}
