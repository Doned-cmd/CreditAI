using CreditAI.Domain.Entities;
using CreditAI.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditAI.Infrastructure.Persistence.Configuration;

public class AgentRunConfiguration
    : IEntityTypeConfiguration<AgentRun>
{
    public void Configure(EntityTypeBuilder<AgentRun> builder)
    {
        builder.ToTable("agent_runs");

        builder.HasKey(x => x.IdRun);

        builder.Property(x => x.IdRun)
            .HasColumnName("id_run");

        builder.Property(x => x.IdSolicitud)
            .HasColumnName("id_solicitud");

        builder.Property(x => x.SessionId)
            .HasColumnName("session_id");

        builder.Property(x => x.PromptVersion)
            .HasColumnName("prompt_version")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Modelo)
            .HasColumnName("modelo")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasColumnType("estado_agent_run")
            .IsRequired();

        builder.Property(x => x.TokensEntrada)
            .HasColumnName("tokens_entrada");

        builder.Property(x => x.TokensSalida)
            .HasColumnName("tokens_salida");

        builder.Property(x => x.CostoEstimado)
            .HasColumnName("costo_estimado")
            .HasPrecision(18, 8);

        builder.Property(x => x.LatenciaMs)
            .HasColumnName("latencia_ms");

        builder.Property(x => x.Error)
            .HasColumnName("error");

        builder.Property(x => x.IniciadoEn)
            .HasColumnName("iniciado_en");

        builder.Property(x => x.FinalizadoEn)
            .HasColumnName("finalizado_en");

        builder.HasOne(x => x.Solicitud)
            .WithMany()
            .HasForeignKey(x => x.IdSolicitud);

        builder.HasMany(x => x.ToolCalls)
            .WithOne(x => x.AgentRun)
            .HasForeignKey(x => x.IdRun)
            .OnDelete(DeleteBehavior.Cascade);
    }
    
}

