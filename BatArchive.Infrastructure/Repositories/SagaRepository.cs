
using BatArchive.Domain.Entities;
using BatArchive.Domain.Interfaces;
using BatArchive.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace BatArchive.Infrastructure.Repositories;

public class SagaRepository
    : Repository<Saga>, ISagaRepository
{
    public SagaRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<bool> PossuiFilmesAsync(int sagaId)
    {
        return await _context.Filmes
            .AnyAsync(f => f.SagaId == sagaId);
    }
}
