
namespace BatArchive.Domain.Entities;

public class Saga
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public int AnoInicio { get; set; }

    public string AtorInicial { get; set; } = string.Empty;

    public ICollection<Filme> Filmes { get; set; } = new List<Filme>();
}
