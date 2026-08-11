using CreditAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditAI.Infrastructure.Persistence.Configurations;

public class IndicadoresSolicitudConfiguration
    : IEntityTypeConfiguration<IndicadoresSolicitud>
{
    public void Configure(
        EntityTypeBuilder<IndicadoresSolicitud> builder)
    {
        builder.ToTable("indicadores_solicitud");

        builder.HasKey(x => x.IdSolicitud);

        builder.Property(x => x.IdSolicitud)
            .HasColumnName("id_solicitud");

        builder.Property(x => x.RazonEndeudamiento)
            .HasColumnName("razon_endeudamiento")
            .HasPrecision(18, 8);

        builder.Property(x => x.MargenNeto)
            .HasColumnName("margen_neto")
            .HasPrecision(18, 8);

        builder.Property(x => x.CoberturaServicioDeuda)
            .HasColumnName("cobertura_servicio_deuda")
            .HasPrecision(18, 8);

        builder.Property(x => x.RelacionMontoVentas)
            .HasColumnName("relacion_monto_ventas")
            .HasPrecision(18, 8);

        builder.Property(x => x.AntiguedadMeses)
            .HasColumnName("antiguedad_meses");

        builder.Property(x => x.CuotaMensualEstimada)
            .HasColumnName("cuota_mensual_estimada")
            .HasPrecision(18, 2);

        builder.Property(x => x.CuotaAnualEstimada)
            .HasColumnName("cuota_anual_estimada")
            .HasPrecision(18, 2);

        builder.Property(x => x.DatosCompletos)
            .HasColumnName("datos_completos");

        builder.Property(x => x.Inconsistencias)
            .HasColumnName("inconsistencias")
            .HasColumnType("jsonb");

        builder.Property(x => x.CalculadoEn)
            .HasColumnName("calculado_en");
    }
}