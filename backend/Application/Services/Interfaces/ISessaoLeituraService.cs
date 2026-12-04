using Application.DTOs.SessaoLeitura;
using Application.Response;

namespace Application.Services.Interfaces;

// O usuarioId vem sempre do token do usuário logado (passado pelo controller)
public interface ISessaoLeituraService
{
    Task<Response<SessaoLeituraDto>> Registrar(CreateSessaoLeituraDto dto, int usuarioId);
    Task<Response<ResumoSemanalDto>> ObterResumoSemanal(int usuarioId);
}
