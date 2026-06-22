using CleanArchitectureTemplate.Domain.Ocorrencias;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitectureTemplate.Infrastructure.Persistence.Configurations;

internal sealed class ComentarioConfiguration : IEntityTypeConfiguration<Comentario>
{
    public void Configure(EntityTypeBuilder<Comentario> builder)
    {
        builder.ToTable("comentarios");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.OcorrenciaId)
            .HasColumnName("ocorrencia_id");

        builder.Property(x => x.Texto)
            .HasColumnName("texto")
            .HasMaxLength(2_000)
            .IsRequired();

        builder.Property(x => x.CriadoEm)
            .HasColumnName("criado_em")
            .IsRequired();

        builder.HasIndex(x => new { x.OcorrenciaId, x.CriadoEm, x.Id })
            .HasDatabaseName("ix_comentarios_ocorrencia_criado_em_id")
            .IsDescending(false, true, true);
    }
}
