using CreditAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditAI.Infrastructure.Persistence.Configuration;

public class DictamenPoliticaConfiguration
    : IEntityTypeConfiguration<DictamenPolitica>
{
    public void Configure(
        EntityTypeBuilder<DictamenPolitica> builder)
    {
        builder.ToTable("dictamen_politicas");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.IdDictamen)
            .HasColumnName("id_dictamen");

        builder.Property(x => x.IdPolitica)
            .HasColumnName("id_politica")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Seccion)
            .HasColumnName("seccion")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.TextoLiteral)
            .HasColumnName("texto_literal")
            .IsRequired();

        builder.Property(x => x.CreadoEn)
            .HasColumnName("creado_en");

        builder.HasOne(x => x.Dictamen)
            .WithMany(x => x.Politicas)
            .HasForeignKey(x => x.IdDictamen)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Politica)
            .WithMany(x => x.Dictamenes)
            .HasForeignKey(x => x.IdPolitica)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.IdDictamen,
            x.IdPolitica
        })
        .IsUnique();

        builder.Property(x => x.Resultado)
            .HasColumnName("resultado")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Justificacion)
            .HasColumnName("justificacion")
            .HasColumnType("text")
            .IsRequired();
    }
}