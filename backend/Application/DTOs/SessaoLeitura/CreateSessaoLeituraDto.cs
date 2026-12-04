using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.SessaoLeitura;

public class CreateSessaoLeituraDto
{
    [Range(1, int.MaxValue, ErrorMessage = "O livro é obrigatório.")]
    public int LivroId { get; set; }

    [Range(1, 1440, ErrorMessage = "Os minutos devem ser entre 1 e 1440 (24 horas).")]
    public int Minutos { get; set; }
}
