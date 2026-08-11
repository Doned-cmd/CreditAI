using System.Text.Json;

namespace CreditAI.Domain.Entities;

public class ToolCall
{
    public Guid IdToolCall { get; set; }

    public Guid IdRun { get; set; }

    public int Secuencia { get; set; }

    public string NombreTool { get; set; } = string.Empty;

    public JsonDocument Argumentos { get; set; } =
        JsonDocument.Parse("{}");

    public JsonDocument? Resultado { get; set; }

    public bool Exitoso { get; set; }

    public string? Error { get; set; }

    public long? LatenciaMs { get; set; }

    public DateTimeOffset EjecutadoEn { get; set; }

    public AgentRun AgentRun { get; set; } = null!;
}