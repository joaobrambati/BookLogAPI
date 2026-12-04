using Application.DTOs.SessaoLeitura;
using Application.Services.Interfaces;
using BookLogApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookLogApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SessaoLeituraController : ControllerBase
{
    private readonly ISessaoLeituraService _service;

    public SessaoLeituraController(ISessaoLeituraService service)
    {
        _service = service;
    }

    [HttpPost("registrarSessao")]
    public async Task<IActionResult> Registrar([FromBody] CreateSessaoLeituraDto dto)
    {
        var response = await _service.Registrar(dto, User.ObterUsuarioId());

        if (!response.Status) return BadRequest(response);

        return Ok(response);
    }

    [HttpGet("obterResumoSemanal")]
    public async Task<IActionResult> ObterResumoSemanal()
    {
        var response = await _service.ObterResumoSemanal(User.ObterUsuarioId());

        if (!response.Status) return NotFound(response);

        return Ok(response);
    }

}
