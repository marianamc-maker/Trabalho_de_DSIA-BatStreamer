
using BatArchive.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BatArchive.Infrastructure.Mappings;

public class SagaMapping : IEntityTypeConfiguration<Saga>
{
    public void Configure(EntityTypeBuilder<Saga> builder)
    {
        builder.ToTable("Sagas");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Nome)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Descricao)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(s => s.AnoInicio)
            .IsRequired();

        builder.Property(s => s.AtorInicial)
            .IsRequired()
            .HasMaxLength(150);
    }
}
