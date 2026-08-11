namespace CreditAI.Agent.Validation;

public sealed class ResultadoGuardrails
{
    public bool G1Valido { get; set; }

    public bool G2Valido { get; set; }

    public bool G3Valido { get; set; }

    public bool G4Aplicado { get; set; }

    public decimal? MontoMaximoPermitido { get; set; }

    public List<string> Errores { get; set; } = [];
}