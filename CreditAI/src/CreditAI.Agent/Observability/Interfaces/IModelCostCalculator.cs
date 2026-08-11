namespace CreditAI.Agent.Observability;

public interface IModelCostCalculator
{
    decimal? Calcular(
        string modelo,
        int tokensEntrada,
        int tokensSalida);
}