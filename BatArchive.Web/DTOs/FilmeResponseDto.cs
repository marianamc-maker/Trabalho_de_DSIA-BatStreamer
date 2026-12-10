
namespace BatArchive.Web.DTOs;

public class FilmeResponseDto
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public int AnoLancamento { get; set; }

    public int DuracaoMinutos { get; set; }

    public string Diretor { get; set; } = string.Empty;

    public int SagaId { get; set; }

    public string SagaNome { get; set; } = string.Empty;
}
