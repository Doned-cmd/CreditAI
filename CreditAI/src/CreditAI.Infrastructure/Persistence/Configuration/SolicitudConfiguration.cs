using CreditAI.Domain.Entities;
using CreditAI.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditAI.Infrastructure.Persistence.Configurations;

public class SolicitudConfiguration
    : IEntityTypeConfiguration<Solicitud>
{
    public void Configure(
        EntityTypeBuilder<Solicitud> builder)
    {
        builder.ToTable("solicitudes");

        builder.HasKey(x => x.IdSolicitud);

        builder.Property(x => x.IdSolicitud)
            .HasColumnName("id_solicitud");

        builder.Property(x => x.NombreEmpresa)
            .HasColumnName("nombre_empresa")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Sector)
            .HasColumnName("sector")
            .HasColumnType("sector_empresa")
            .IsRequired();

        builder.Property(x => x.GarantiaOfrecida)
            .HasColumnName("garantia_ofrecida")
            .HasColumnType("tipo_garantia")
            .IsRequired();

        builder.Property(x => x.MesesOperacion)
            .HasColumnName("meses_operacion");

        builder.Property(x => x.MontoSolicitado)
            .HasColumnName("monto_solicitado")
            .HasPrecision(18, 2);

        builder.Property(x => x.PlazoMeses)
            .HasColumnName("plazo_meses");

        builder.Property(x => x.DestinoFondos)
            .HasColumnName("destino_fondos")
            .IsRequired();

        builder.Property(x => x.VentasAnuales)
            .HasColumnName("ventas_anuales")
            .HasPrecision(18, 2);

        builder.Property(x => x.UtilidadNeta)
            .HasColumnName("utilidad_neta")
            .HasPrecision(18, 2);

        builder.Property(x => x.ActivosTotales)
            .HasColumnName("activos_totales")
            .HasPrecision(18, 2);

        builder.Property(x => x.PasivosTotales)
            .HasColumnName("pasivos_totales")
            .HasPrecision(18, 2);

        builder.Property(x => x.DeudaVigenteAnual)
            .HasColumnName("deuda_vigente_anual")
            .HasPrecision(18, 2);

        builder.Property(x => x.ScoreHistorial)
            .HasColumnName("score_historial");

        builder.Property(x => x.FechaSolicitud)
            .HasColumnName("fecha_solicitud");

        builder.Property(x => x.CreadoEn)
            .HasColumnName("creado_en");

        builder.Property(x => x.ActualizadoEn)
            .HasColumnName("actualizado_en");

        builder.HasOne(x => x.Indicadores)
            .WithOne(x => x.Solicitud)
            .HasForeignKey<IndicadoresSolicitud>(
                x => x.IdSolicitud);

        builder.HasMany(x => x.Dictamenes)
            .WithOne(x => x.Solicitud)
            .HasForeignKey(x => x.IdSolicitud);
    }
}