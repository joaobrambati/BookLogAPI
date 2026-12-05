using Application.DTOs.Auth;
using Application.Response;
using Application.Services.Interfaces;
using AutoMapper;
using Domain.Entities;
using Application.Resources;
using Infrastructure.Google.Interfaces;
using Infrastructure.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

namespace Application.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<Mensagens> _localizer;
    private readonly IFilaEmail _filaEmail;
    private readonly IGoogleAuthService _googleAuthService;

    public AuthService(IUsuarioRepository usuarioRepository, ITokenService tokenService, IPasswordHasher<Usuario> passwordHasher, IMapper mapper, IStringLocalizer<Mensagens> localizer, IFilaEmail filaEmail, IGoogleAuthService googleAuthService)
    {
        _usuarioRepository = usuarioRepository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
        _localizer = localizer;
        _filaEmail = filaEmail;
        _googleAuthService = googleAuthService;
    }

    public async Task<Response<AuthResponseDto>> Registrar(RegistrarDto dto)
    {
        try
        {
            dto.Email = dto.Email.Trim().ToLowerInvariant();

            var usuarioExistente = await _usuarioRepository.GetByEmail(dto.Email);

            if (usuarioExistente is not null)
                return Response<AuthResponseDto>.Error(_localizer["Já existe um usuário com este email."]);

            var usuario = _mapper.Map<Usuario>(dto);
            usuario.SenhaHash = _passwordHasher.HashPassword(usuario, dto.Senha);

            await _usuarioRepository.Create(usuario);
            await _usuarioRepository.SaveChangesAsync();

            // Só enfileira: o envio é feito em segundo plano e uma falha no e-mail não afeta o cadastro
            _filaEmail.EnfileirarBoasVindas(usuario);

            return Response<AuthResponseDto>.Success(GerarResposta(usuario), _localizer["Usuário cadastrado com sucesso."]);
        }
        catch (Exception ex)
        {
            return Response<AuthResponseDto>.Error(ex.Message);
        }
    }

    public async Task<Response<AuthResponseDto>> Login(LoginDto dto)
    {
        try
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            var usuario = await _usuarioRepository.GetByEmail(email);

            if (usuario is null || usuario.SenhaHash is null)
                return Response<AuthResponseDto>.Error(_localizer["Email ou senha inválidos."]);

            var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, dto.Senha);

            if (resultado == PasswordVerificationResult.Failed)
                return Response<AuthResponseDto>.Error(_localizer["Email ou senha inválidos."]);

            return Response<AuthResponseDto>.Success(GerarResposta(usuario), _localizer["Login realizado com sucesso."]);
        }
        catch (Exception ex)
        {
            return Response<AuthResponseDto>.Error(ex.Message);
        }
    }

    public async Task<Response<AuthResponseDto>> LoginGoogle(GoogleLoginDto dto)
    {
        try
        {
            var google = await _googleAuthService.ValidarToken(dto.IdToken);

            // O Google só entrega e-mail verificado, mas confere mesmo assim antes de juntar contas pelo e-mail
            if (google is null || !google.EmailVerificado)
                return Response<AuthResponseDto>.Error(_localizer["Login com Google inválido."]);

            var email = google.Email.Trim().ToLowerInvariant();

            // 1. Já entrou com essa conta Google antes
            var usuario = await _usuarioRepository.GetByGoogleId(google.GoogleId);

            if (usuario is not null)
                return Response<AuthResponseDto>.Success(GerarResposta(usuario), _localizer["Login realizado com sucesso."]);

            // 2. Já tem conta com e-mail e senha: liga a conta Google a ela (mesma conta, mesmos livros)
            usuario = await _usuarioRepository.GetByEmail(email);

            if (usuario is not null)
            {
                usuario.GoogleId = google.GoogleId;

                _usuarioRepository.Update(usuario);
                await _usuarioRepository.SaveChangesAsync();

                return Response<AuthResponseDto>.Success(GerarResposta(usuario), _localizer["Login realizado com sucesso."]);
            }

            // 3. Primeiro acesso: cria o usuário (sem senha) com nome e foto da conta Google
            var nome = string.IsNullOrWhiteSpace(google.Nome) ? email.Split('@')[0] : google.Nome.Trim();

            usuario = new Usuario
            {
                Nome = nome.Length > 200 ? nome[..200] : nome,
                Email = email,
                GoogleId = google.GoogleId,
                FotoUrl = google.FotoUrl,
                IdiomaPreferido = dto.IdiomaPreferido
            };

            await _usuarioRepository.Create(usuario);
            await _usuarioRepository.SaveChangesAsync();

            // Só enfileira: o envio é feito em segundo plano e uma falha no e-mail não afeta o cadastro
            _filaEmail.EnfileirarBoasVindas(usuario);

            return Response<AuthResponseDto>.Success(GerarResposta(usuario), _localizer["Usuário cadastrado com sucesso."]);
        }
        catch (Exception ex)
        {
            return Response<AuthResponseDto>.Error(ex.Message);
        }
    }

    private AuthResponseDto GerarResposta(Usuario usuario)
    {
        var (token, expiracao) = _tokenService.GerarToken(usuario);

        return new AuthResponseDto
        {
            Token = token,
            Expiracao = expiracao
        };
    }
}
