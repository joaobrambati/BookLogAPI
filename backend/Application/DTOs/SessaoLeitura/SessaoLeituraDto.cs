namespace Application.DTOs.SessaoLeitura;

public class SessaoLeituraDto
{
    public int Id { get; set; }
    public int LivroId { get; set; }
    public int Minutos { get; set; }
    public DateTime DataLeitura { get; set; }
}
