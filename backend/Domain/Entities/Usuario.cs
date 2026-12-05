using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Usuario
{
    [Key]
    public int Id { get; set; }
    public required string Nome { get; set; }
    public required string Email { get; set; }
    public string? SenhaHash { get; set; }
    public string? GoogleId { get; set; }
    public string? FotoUrl { get; set; }
    public int? MetaSemanalMinutos { get; set; }
    public string IdiomaPreferido { get; set; } = "pt-BR";
}
