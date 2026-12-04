namespace Application.DTOs.SessaoLeitura;

public class ResumoSemanalDto
{
    public DateOnly InicioSemana { get; set; }
    public DateOnly FimSemana { get; set; }
    public int TotalMinutos { get; set; }
    public int? MetaSemanalMinutos { get; set; }
    public List<LeituraPorLivroDto> Livros { get; set; } = [];
}

public class LeituraPorLivroDto
{
    public int LivroId { get; set; }
    public string NomeLivro { get; set; } = null!;
    public int Minutos { get; set; }
}
