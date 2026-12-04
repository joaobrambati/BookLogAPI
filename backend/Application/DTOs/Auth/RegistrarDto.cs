using Application.Helpers;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

public class RegistrarDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(200, ErrorMessage = "O nome deve ter no máximo 200 caracteres.")]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Email inválido.")]
    [StringLength(254, ErrorMessage = "O email deve ter no máximo 254 caracteres.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "A senha deve ter entre 8 e 100 caracteres.")]
    public string Senha { get; set; } = null!;

    [Range(1, 10080, ErrorMessage = "A meta semanal deve ser entre 1 minuto e 168 horas (uma semana).")]
    public int? MetaSemanalMinutos { get; set; }

    [Required(ErrorMessage = "O idioma é obrigatório.")]
    [IdiomaSuportado(ErrorMessage = "Idioma não suportado.")]
    public string IdiomaPreferido { get; set; } = IdiomaHelper.Padrao;
}
