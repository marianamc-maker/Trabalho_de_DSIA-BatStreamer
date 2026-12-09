
using BatArchive.Domain.Entities;

namespace BatArchive.Domain.Interfaces;

public interface ISagaRepository : IRepository<Saga>
{
    Task<bool> PossuiFilmesAsync(int sagaId);
}
