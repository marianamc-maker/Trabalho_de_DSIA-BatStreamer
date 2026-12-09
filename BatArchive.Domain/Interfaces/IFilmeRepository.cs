
using BatArchive.Domain.Entities;

namespace BatArchive.Domain.Interfaces;

public interface IFilmeRepository : IRepository<Filme>
{
    Task<IEnumerable<Filme>> GetAllWithSagaAsync();

    Task<bool> ExisteFilmeAsync(
        string titulo,
        int anoLancamento,
        int sagaId,
        int? ignorarId = null
    );
}
