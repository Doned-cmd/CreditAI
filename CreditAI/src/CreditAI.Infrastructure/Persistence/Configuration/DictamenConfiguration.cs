using CreditAI.Domain.Entities;
using CreditAI.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditAI.Infrastructure.Persistence.Configuration;

public class DictamenConfiguration
    : IEntityTypeConfiguration<Dictamen>
{
    public void Configure(EntityTypeBuilder<Dictamen> builder)
    {
        builder.ToTable("dictamenes");

        builder.HasKey(x => x.IdDictamen);

        builder.Property(x => x.IdDictamen)
            .HasColumnName("id_dictamen");

        builder.Property(x => x.IdSolicitud)
            .HasColumnName("id_solicitud");

        builder.Property(x => x.Decision)
            .HasColumnName("decision")
            .HasColumnType("decision_dictamen")
            .IsRequired();

        builder.Property(x => x.MontoRecomendado)
            .HasColumnName("monto_recomendado")
            .HasPrecision(18, 2);

        builder.Property(x => x.PlazoRecomendadoMeses)
            .HasColumnName("plazo_recomendado_meses");

        builder.Property(x => x.NivelRiesgo)
            .HasColumnName("nivel_riesgo")
            .HasColumnType("nivel_riesgo")
            .IsRequired();

        builder.Property(x => x.RequiereAutorizacionHumana)
            .HasColumnName("requiere_autorizacion_humana");

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasColumnType("estado_dictamen")
            .IsRequired();

        builder.Property(x => x.Confianza)
            .HasColumnName("confianza")
            .HasPrecision(5, 4);

        builder.Property(x => x.Motivos)
            .HasColumnName("motivos")
            .HasColumnType("jsonb");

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

        builder.Property(x => x.MontoMaximoPolitica)
            .HasColumnName("monto_maximo_politica")
            .HasPrecision(18, 2);

        builder.Property(x => x.ClaveIdempotencia)
            .HasColumnName("clave_idempotencia");

        builder.Property(x => x.CreadoEn)
            .HasColumnName("creado_en");

        builder.Property(x => x.ActualizadoEn)
            .HasColumnName("actualizado_en");

        builder.HasOne(x => x.Solicitud)
            .WithMany(x => x.Dictamenes)
            .HasForeignKey(x => x.IdSolicitud);

        builder.HasMany(x => x.Politicas)
            .WithOne(x => x.Dictamen)
            .HasForeignKey(x => x.IdDictamen);

        builder.Property(x => x.ActualizadoEn)
            .HasColumnName("actualizado_en");
    }

    private static string ConvertirDecisionAString(
        DecisionDictamen decision)
    {
        return decision switch
        {
            DecisionDictamen.Aprobado => "APROBADO",
            DecisionDictamen.Rechazado => "RECHAZADO",
            DecisionDictamen.EscaladoAComite => "ESCALADO_A_COMITE",
            _ => throw new ArgumentOutOfRangeException(nameof(decision))
        };
    }

    private static DecisionDictamen ConvertirStringADecision(
        string decision)
    {
        return decision switch
        {
            "APROBADO" => DecisionDictamen.Aprobado,
            "RECHAZADO" => DecisionDictamen.Rechazado,
            "ESCALADO_A_COMITE" => DecisionDictamen.EscaladoAComite,
            _ => throw new ArgumentOutOfRangeException(nameof(decision))
        };
    }

    private static string ConvertirEstadoAString(
        EstadoDictamen estado)
    {
        return estado switch
        {
            EstadoDictamen.Borrador => "BORRADOR",
            EstadoDictamen.PendienteAutorizacion => "PENDIENTE_AUTORIZACION",
            EstadoDictamen.Confirmado => "CONFIRMADO",
            EstadoDictamen.RechazadoPorAnalista => "RECHAZADO_POR_ANALISTA",
            _ => throw new ArgumentOutOfRangeException(nameof(estado))
        };
    }

    private static EstadoDictamen ConvertirStringAEstado(
        string estado)
    {
        return estado switch
        {
            "BORRADOR" => EstadoDictamen.Borrador,
            "PENDIENTE_AUTORIZACION" => EstadoDictamen.PendienteAutorizacion,
            "CONFIRMADO" => EstadoDictamen.Confirmado,
            "RECHAZADO_POR_ANALISTA" => EstadoDictamen.RechazadoPorAnalista,
            _ => throw new ArgumentOutOfRangeException(nameof(estado))
        };
    }
}