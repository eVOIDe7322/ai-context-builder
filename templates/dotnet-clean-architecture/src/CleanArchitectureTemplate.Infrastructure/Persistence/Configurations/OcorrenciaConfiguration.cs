using CleanArchitectureTemplate.Domain.Ocorrencias;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitectureTemplate.Infrastructure.Persistence.Configurations;

internal sealed class OcorrenciaConfiguration : IEntityTypeConfiguration<Ocorrencia>
{
    public void Configure(EntityTypeBuilder<Ocorrencia> builder)
    {
        builder.ToTable("ocorrencias");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.Titulo)
            .HasColumnName("titulo")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.CriadoEm)
            .HasColumnName("criado_em")
            .IsRequired();

        builder.HasIndex(x => new { x.CriadoEm, x.Id })
            .HasDatabaseName("ix_ocorrencias_criado_em_id")
            .IsDescending();

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("ix_ocorrencias_status");

        builder.HasMany(x => x.Comentarios)
            .WithOne()
            .HasForeignKey(x => x.OcorrenciaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Comentarios)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
