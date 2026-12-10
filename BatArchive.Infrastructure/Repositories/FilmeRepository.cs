
using BatArchive.Domain.Entities;
using BatArchive.Domain.Interfaces;
using BatArchive.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace BatArchive.Infrastructure.Repositories;

public class FilmeRepository
    : Repository<Filme>, IFilmeRepository
{
    public FilmeRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<IEnumerable<Filme>> GetAllWithSagaAsync()
    {
        return await _context.Filmes
            .Include(f => f.Saga)
            .ToListAsync();
    }

    public async Task<bool> ExisteFilmeAsync(
        string titulo,
        int anoLancamento,
        int sagaId,
        int? ignorarId = null
    )
    {
        string tituloNormalizado = titulo.Trim().ToLower();

        return await _context.Filmes.AnyAsync(f =>
            f.Titulo.Trim().ToLower() == tituloNormalizado &&
            f.AnoLancamento == anoLancamento &&
            f.SagaId == sagaId &&
            (!ignorarId.HasValue || f.Id != ignorarId.Value)
        );
    }
}
