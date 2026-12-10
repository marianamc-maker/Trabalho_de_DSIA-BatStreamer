
using BatArchive.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BatArchive.Infrastructure.Mappings;

public class FilmeMapping : IEntityTypeConfiguration<Filme>
{
    public void Configure(EntityTypeBuilder<Filme> builder)
    {
        builder.ToTable("Filmes");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Titulo)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.AnoLancamento)
            .IsRequired();

        builder.Property(f => f.DuracaoMinutos)
            .IsRequired();

        builder.Property(f => f.Diretor)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(f => f.SagaId)
            .IsRequired();

        builder.HasOne(f => f.Saga)
            .WithMany(s => s.Filmes)
            .HasForeignKey(f => f.SagaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
