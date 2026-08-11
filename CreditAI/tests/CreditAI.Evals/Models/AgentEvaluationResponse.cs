using System.Text.Json;

namespace CreditAI.Evals.Models;

public class AgentEvaluationResponse
{
    public Guid? IdRun { get; set; }

    public EvalDictamen? Dictamen { get; set; }

    public JsonElement? Guardrails { get; set; }

    public string? Error { get; set; }
}

public class EvalDictamen
{
    public Guid IdDictamen { get; set; }

    public string Decision { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;

    public decimal MontoRecomendado { get; set; }

    public int PlazoRecomendadoMeses { get; set; }

    public string NivelRiesgo { get; set; } = string.Empty;

    public bool RequiereAutorizacionHumana { get; set; }

    public decimal Confianza { get; set; }

    public List<EvalPolitica> Politicas { get; set; } = [];
}

public class EvalPolitica
{
    public string IdPolitica { get; set; } = string.Empty;

    public string Seccion { get; set; } = string.Empty;

    public string TextoLiteral { get; set; } = string.Empty;

    public string Resultado { get; set; } = string.Empty;

    public string Justificacion { get; set; } = string.Empty;
}