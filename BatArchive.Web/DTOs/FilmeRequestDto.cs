
using System.ComponentModel.DataAnnotations;

namespace BatArchive.Web.DTOs;

public class FilmeRequestDto
{
    [Required(ErrorMessage = "Informe o título do filme.")]
    [StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    public int AnoLancamento { get; set; }

    public int DuracaoMinutos { get; set; }

    [Required(ErrorMessage = "Informe o diretor do filme.")]
    [StringLength(150)]
    public string Diretor { get; set; } = string.Empty;

    public int SagaId { get; set; }
}
