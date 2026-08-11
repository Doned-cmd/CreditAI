namespace CreditAI.Evals.Models;

public class EvalFixture
{
    public required EvalCase Caso { get; init; }

    public required SolicitudEval Solicitud { get; init; }

    public required IndicadoresEval Indicadores { get; init; }
}