using Application.DTOs.Auth;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookLogApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] RegistrarDto dto)
    {
        var response = await _service.Registrar(dto);

        if (!response.Status) return BadRequest(response);

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var response = await _service.Login(dto);

        if (!response.Status) return Unauthorized(response);

        return Ok(response);
    }

    // Login e cadastro pelo Google: se for o primeiro acesso, cria o usuário
    [HttpPost("google")]
    public async Task<IActionResult> LoginGoogle([FromBody] GoogleLoginDto dto)
    {
        var response = await _service.LoginGoogle(dto);

        if (!response.Status) return Unauthorized(response);

        return Ok(response);
    }

}
