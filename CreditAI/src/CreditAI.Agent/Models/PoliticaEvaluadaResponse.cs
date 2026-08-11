namespace CreditAI.Agent.Models;

public sealed class PoliticaEvaluadaResponse
{
    public required string IdPolitica { get; set; }

    public required string Seccion { get; set; }

    public required string TextoLiteral { get; set; }

    public required string Resultado { get; set; }

    public required string Justificacion { get; set; }
}