using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class SessaoLeitura
{
    [Key]
    public int Id { get; set; }
    public int Minutos { get; set; }
    public DateTime DataLeitura { get; set; }

    public int LivroId { get; set; }
    public Livro Livro { get; set; } = null!;

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
}
