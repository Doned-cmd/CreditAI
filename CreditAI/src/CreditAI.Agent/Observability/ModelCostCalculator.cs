namespace CreditAI.Agent.Observability;

public class ModelCostCalculator
    : IModelCostCalculator
{
    public decimal? Calcular(
        string modelo,
        int tokensEntrada,
        int tokensSalida)
    {
        // openrouter/free:
        // no tenemos un precio estable que debamos asumir.
        if (modelo.Equals(
            "openrouter/free",
            StringComparison.OrdinalIgnoreCase))
        {
            return 0m;
        }

        // Cuando fijemos el modelo pagado
        // agregamos aquí sus precios.
        return null;
    }
}