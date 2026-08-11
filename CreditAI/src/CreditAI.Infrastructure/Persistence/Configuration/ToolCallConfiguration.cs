using CreditAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ToolCallConfiguration
    : IEntityTypeConfiguration<ToolCall>
{
    public void Configure(EntityTypeBuilder<ToolCall> builder)
    {
        builder.ToTable("tool_calls");

        builder.HasKey(x => x.IdToolCall);

        builder.Property(x => x.IdToolCall)
            .HasColumnName("id_tool_call");

        builder.Property(x => x.IdRun)
            .HasColumnName("id_run");

        builder.Property(x => x.Secuencia)
            .HasColumnName("secuencia");

        builder.Property(x => x.NombreTool)
            .HasColumnName("nombre_tool");

        builder.Property(x => x.Argumentos)
            .HasColumnName("argumentos")
            .HasColumnType("jsonb");

        builder.Property(x => x.Resultado)
            .HasColumnName("resultado")
            .HasColumnType("jsonb");

        builder.Property(x => x.Exitoso)
            .HasColumnName("exitoso");

        builder.Property(x => x.Error)
            .HasColumnName("error");

        builder.Property(x => x.LatenciaMs)
            .HasColumnName("latencia_ms");

        builder.Property(x => x.EjecutadoEn)
            .HasColumnName("ejecutado_en");

        builder.HasOne(x => x.AgentRun)
            .WithMany(x => x.ToolCalls)
            .HasForeignKey(x => x.IdRun);
    }
}