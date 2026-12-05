using Application.Helpers;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

public class GoogleLoginDto
{
    // Token (credential) que o botão do Google entrega para o front
    [Required(ErrorMessage = "O token do Google é obrigatório.")]
    public string IdToken { get; set; } = null!;

    // Usado só se for o primeiro acesso (cadastro): o front envia o idioma atual do app
    [IdiomaSuportado(ErrorMessage = "Idioma não suportado.")]
    public string IdiomaPreferido { get; set; } = IdiomaHelper.Padrao;
}
