
using BatArchive.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BatArchive.Infrastructure.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options
    ) : base(options)
    {
    }

    public DbSet<Saga> Sagas { get; set; } = null!;

    public DbSet<Filme> Filmes { get; set; } = null!;

    protected override void OnModelCreating(
        ModelBuilder modelBuilder
    )
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly
        );
    }
}
