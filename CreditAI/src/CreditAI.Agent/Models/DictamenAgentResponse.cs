namespace CreditAI.Agent.Models;

public sealed class DictamenAgentResponse
{
    public required string Decision { get; set; }

    public required decimal MontoRecomendado { get; set; }

    public required int PlazoRecomendadoMeses { get; set; }

    public required string NivelRiesgo { get; set; }

    public required bool RequiereAutorizacionHumana { get; set; }

    public required decimal Confianza { get; set; }

    public required List<MotivoDictamenResponse> Motivos { get; set; }

    public required List<PoliticaEvaluadaResponse> Politicas { get; set; }
}