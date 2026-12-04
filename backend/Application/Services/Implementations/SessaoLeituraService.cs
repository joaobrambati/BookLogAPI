using Application.DTOs.SessaoLeitura;
using Application.Response;
using Application.Services.Interfaces;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Repositories.Interfaces;

namespace Application.Services.Implementations;

public class SessaoLeituraService : ISessaoLeituraService
{
    // A semana (segunda a domingo) é calculada no horário de Brasília
    private static readonly TimeZoneInfo FusoBrasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    private readonly ISessaoLeituraRepository _repository;
    private readonly ILivroRepository _livroRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IMapper _mapper;

    public SessaoLeituraService(ISessaoLeituraRepository repository, ILivroRepository livroRepository, IUsuarioRepository usuarioRepository, IMapper mapper)
    {
        _repository = repository;
        _livroRepository = livroRepository;
        _usuarioRepository = usuarioRepository;
        _mapper = mapper;
    }

    public async Task<Response<SessaoLeituraDto>> Registrar(CreateSessaoLeituraDto dto, int usuarioId)
    {
        try
        {
            var livro = await _livroRepository.GetById(dto.LivroId);

            if (livro is null || livro.UsuarioId != usuarioId)
                return Response<SessaoLeituraDto>.NotFound("Livro não encontrado.");

            var sessao = _mapper.Map<SessaoLeitura>(dto);
            sessao.UsuarioId = usuarioId;
            sessao.DataLeitura = DateTime.UtcNow;

            await _repository.Create(sessao);
            await _repository.SaveChangesAsync();

            var sessaoMapeada = _mapper.Map<SessaoLeituraDto>(sessao);

            return Response<SessaoLeituraDto>.Success(sessaoMapeada, "Leitura registrada com sucesso.");
        }
        catch (Exception ex)
        {
            return Response<SessaoLeituraDto>.Error(ex.Message);
        }
    }

    public async Task<Response<ResumoSemanalDto>> ObterResumoSemanal(int usuarioId)
    {
        try
        {
            var usuario = await _usuarioRepository.GetById(usuarioId);

            if (usuario is null)
                return Response<ResumoSemanalDto>.NotFound("Usuário não encontrado.");

            // Segunda-feira da semana atual (no horário de Brasília)
            var hoje = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, FusoBrasilia));
            var diasDesdeSegunda = ((int)hoje.DayOfWeek + 6) % 7;
            var inicioSemana = hoje.AddDays(-diasDesdeSegunda);
            var fimSemana = inicioSemana.AddDays(6);

            // Converte o período para UTC, que é como a data fica salva no banco
            var inicioUtc = TimeZoneInfo.ConvertTimeToUtc(inicioSemana.ToDateTime(TimeOnly.MinValue), FusoBrasilia);
            var fimUtc = TimeZoneInfo.ConvertTimeToUtc(fimSemana.AddDays(1).ToDateTime(TimeOnly.MinValue), FusoBrasilia);

            var sessoes = await _repository.GetByPeriodo(usuarioId, inicioUtc, fimUtc);

            var livros = sessoes
                .GroupBy(s => new { s.LivroId, s.Livro.Nome })
                .Select(g => new LeituraPorLivroDto { LivroId = g.Key.LivroId, NomeLivro = g.Key.Nome, Minutos = g.Sum(s => s.Minutos) })
                .OrderByDescending(l => l.Minutos)
                .ToList();

            var resumo = new ResumoSemanalDto
            {
                InicioSemana = inicioSemana,
                FimSemana = fimSemana,
                TotalMinutos = sessoes.Sum(s => s.Minutos),
                MetaSemanalMinutos = usuario.MetaSemanalMinutos,
                Livros = livros
            };

            return Response<ResumoSemanalDto>.Success(resumo, "Resumo semanal exibido com sucesso.");
        }
        catch (Exception ex)
        {
            return Response<ResumoSemanalDto>.Error(ex.Message);
        }
    }
}
