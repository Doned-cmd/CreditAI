using CreditAI.Domain.Entities;
using CreditAI.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditAI.Infrastructure.Persistence.Configuration;

public class PoliticaConfiguration
    : IEntityTypeConfiguration<Politica>
{
    public void Configure(EntityTypeBuilder<Politica> builder)
    {
        builder.ToTable("politicas");

        builder.HasKey(x => x.IdPolitica);

        builder.Property(x => x.IdPolitica)
            .HasColumnName("id_politica")
            .HasMaxLength(50);

        builder.Property(x => x.Seccion)
            .HasColumnName("seccion")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Categoria)
            .HasColumnName("categoria")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .HasColumnType("tipo_politica")
            .IsRequired();

        builder.Property(x => x.Texto)
            .HasColumnName("texto")
            .IsRequired();

        builder.Property(x => x.Severidad)
            .HasColumnName("severidad")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.Version)
            .HasColumnName("version")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.VigenteDesde)
            .HasColumnName("vigente_desde");

        builder.Property(x => x.VigenteHasta)
            .HasColumnName("vigente_hasta");

        builder.Property(x => x.Activa)
            .HasColumnName("activa");

        builder.Property(x => x.ModificaPoliticaId)
            .HasColumnName("modifica_politica_id");

        builder.Property(x => x.Condiciones)
            .HasColumnName("condiciones")
            .HasColumnType("jsonb");

        builder.Property(x => x.Efectos)
            .HasColumnName("efectos")
            .HasColumnType("jsonb");

        builder.Property(x => x.CreadoEn)
            .HasColumnName("creado_en");

        // Relación autorreferenciada:
        // una excepción puede modificar otra política.
        builder.HasOne(x => x.ModificaPolitica)
            .WithMany(x => x.Excepciones)
            .HasForeignKey(x => x.ModificaPoliticaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Dictamenes)
            .WithOne(x => x.Politica)
            .HasForeignKey(x => x.IdPolitica);
    }


}