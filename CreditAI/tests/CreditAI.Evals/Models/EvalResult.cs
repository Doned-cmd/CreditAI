namespace CreditAI.Evals.Models;

public class EvalResult
{
    public required string Nombre { get; init; }

    public bool Exitoso { get; init; }

    public List<string> Validaciones { get; init; } = [];

    public List<string> Errores { get; init; } = [];

    public long LatenciaMs { get; init; }

    public Guid? IdRun { get; init; }

    public string? DecisionObtenida { get; init; }

    public string? EstadoObtenido { get; init; }
}