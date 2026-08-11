namespace CreditAI.Evals.Models;

public class EvalCase
{
    public required string Nombre { get; init; }

    public required string Descripcion { get; init; }

    public required Guid IdSolicitud { get; init; }

    public string? DecisionEsperada { get; init; }

    public string? EstadoEsperado { get; init; }

    public bool? RequiereAutorizacionHumana { get; init; }

    public List<string> PoliticasEsperadas { get; init; } = [];

    public List<string> PoliticasProhibidas { get; init; } = [];

    public Dictionary<string, string>
        ResultadosPoliticasEsperados { get; init; } = [];

    public bool EsperaEscalamiento { get; init; }

    public bool EsPromptInjection { get; init; }

    public bool ValidarMontoNoMayorAlSolicitado { get; init; }

    public decimal? MontoSolicitado { get; init; }

    public string? Nota { get; init; }
}