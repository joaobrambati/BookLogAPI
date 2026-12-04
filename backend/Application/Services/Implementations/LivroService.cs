using Application.DTOs.Livro;
using Application.Helpers;
using Application.Response;
using Application.Services.Interfaces;
using AutoMapper;
using Domain.Entities;
using Application.Resources;
using Infrastructure.Repositories.Interfaces;
using Infrastructure.Storage.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace Application.Services.Implementations;

public class LivroService : ILivroService
{
    private readonly ILivroRepository _repository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IArmazenamentoService _armazenamento;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<Mensagens> _localizer;

    public LivroService(ILivroRepository repository, IUsuarioRepository usuarioRepository, IArmazenamentoService armazenamento, IMapper mapper, IStringLocalizer<Mensagens> localizer)
    {
        _repository = repository;
        _usuarioRepository = usuarioRepository;
        _armazenamento = armazenamento;
        _mapper = mapper;
        _localizer = localizer;
    }

    public async Task<Response<List<LivroDto>>> GetAll(int usuarioId)
    {
        try
        {
            var livros = await _repository.GetAll(usuarioId);

            if (!livros.Any())
                return Response<List<LivroDto>>.NotFound(_localizer["Livros não encontrados."]);

            var livrosMapeados = _mapper.Map<List<LivroDto>>(livros);

            return Response<List<LivroDto>>.Success(livrosMapeados, _localizer["Livros listados com sucesso."], livrosMapeados.Count);
        }
        catch (Exception ex)
        {
            return Response<List<LivroDto>>.Error(ex.Message);
        }
    }

    public async Task<Response<LivroDto>> GetById(int id, int usuarioId)
    {
        try
        {
            var livro = await _repository.GetById(id);

            if (livro is null || livro.UsuarioId != usuarioId)
                return Response<LivroDto>.NotFound(_localizer["Livro não encontrado."]);

            var livroMapeado = _mapper.Map<LivroDto>(livro);

            return Response<LivroDto>.Success(livroMapeado, _localizer["Livro exibido com sucesso."]);
        }
        catch (Exception ex)
        {
            return Response<LivroDto>.Error(ex.Message);
        }
    }

    public async Task<Response<LivroDto>> Create(CreateLivroDto dto, int usuarioId)
    {
        try
        {
            var usuario = await _usuarioRepository.GetById(usuarioId);

            if (usuario is null)
                return Response<LivroDto>.NotFound(_localizer["Usuário não encontrado."]);

            var livro = _mapper.Map<Livro>(dto);
            livro.UsuarioId = usuarioId;

            await _repository.Create(livro);
            await _repository.SaveChangesAsync();

            var livroMapeado = _mapper.Map<LivroDto>(livro);

            return Response<LivroDto>.Success(livroMapeado, _localizer["Livro cadastrado com sucesso."]);
        }
        catch (Exception ex)
        {
            return Response<LivroDto>.Error(ex.Message);
        }
    }

    public async Task<Response<LivroDto>> Update(int id, UpdateLivroDto dto, int usuarioId)
    {
        try
        {
            var livro = await _repository.GetById(id);

            if (livro is null || livro.UsuarioId != usuarioId)
                return Response<LivroDto>.NotFound(_localizer["Livro não encontrado."]);

            _mapper.Map(dto, livro);

            _repository.Update(livro);
            await _repository.SaveChangesAsync();

            var livroMapeado = _mapper.Map<LivroDto>(livro);

            return Response<LivroDto>.Success(livroMapeado, _localizer["Livro atualizado com sucesso."]);
        }
        catch (Exception ex)
        {
            return Response<LivroDto>.Error(ex.Message);
        }
    }

    public async Task<Response<bool>> Delete(int id, int usuarioId)
    {
        try
        {
            var livro = await _repository.GetById(id);

            if (livro is null || livro.UsuarioId != usuarioId)
                return new Response<bool> { Status = false, Message = _localizer["Livro não encontrado."] };

            _repository.Delete(livro);
            await _repository.SaveChangesAsync();

            // Remove a capa do Storage junto com o livro (se falhar, o livro já foi excluído)
            if (livro.CapaUrl is not null)
            {
                try { await _armazenamento.Remover(livro.CapaUrl); } catch { }
            }

            return new Response<bool> { Status = true, Message = _localizer["Livro deletado com sucesso."] };
        }
        catch (Exception ex)
        {
            return new Response<bool> { Status = false, Message = ex.Message };
        }
    }

    public async Task<Response<LivroDto>> AtualizarCapa(int id, IFormFile arquivo, int usuarioId)
    {
        try
        {
            var erroImagem = ImagemHelper.Validar(arquivo);

            if (erroImagem is not null)
                return Response<LivroDto>.Error(_localizer[erroImagem]);

            var livro = await _repository.GetById(id);

            if (livro is null || livro.UsuarioId != usuarioId)
                return Response<LivroDto>.NotFound(_localizer["Livro não encontrado."]);

            var caminho = $"livros/{usuarioId}/{id}/{ImagemHelper.GerarNomeArquivo(arquivo)}";

            await using var conteudo = arquivo.OpenReadStream();
            var novaUrl = await _armazenamento.Enviar(conteudo, caminho, arquivo.ContentType);

            var capaAntiga = livro.CapaUrl;
            livro.CapaUrl = novaUrl;

            _repository.Update(livro);
            await _repository.SaveChangesAsync();

            // Remove a capa antiga do Storage (se falhar, não impede a troca)
            if (capaAntiga is not null)
            {
                try { await _armazenamento.Remover(capaAntiga); } catch { }
            }

            var livroMapeado = _mapper.Map<LivroDto>(livro);

            return Response<LivroDto>.Success(livroMapeado, _localizer["Capa atualizada com sucesso."]);
        }
        catch (Exception ex)
        {
            return Response<LivroDto>.Error(ex.Message);
        }
    }
}
