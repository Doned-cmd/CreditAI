using CreditAI.Domain.Enums;

namespace CreditAI.Domain.Entities;

public class AgentRun
{
    public Guid IdRun { get; set; }

    public Guid? IdSolicitud { get; set; }

    public Guid SessionId { get; set; }

    public string PromptVersion { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    public EstadoAgentRun Estado { get; set; }

    public int TokensEntrada { get; set; }

    public int TokensSalida { get; set; }

    public decimal? CostoEstimado { get; set; }

    public long? LatenciaMs { get; set; }

    public string? Error { get; set; }

    public DateTimeOffset IniciadoEn { get; set; }

    public DateTimeOffset? FinalizadoEn { get; set; }

    public Solicitud? Solicitud { get; set; }

    public ICollection<ToolCall> ToolCalls { get; set; } = [];
}