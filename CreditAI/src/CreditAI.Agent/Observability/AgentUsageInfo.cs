namespace CreditAI.Agent.Observability;

public sealed record AgentUsageInfo(
    int TokensEntrada,
    int TokensSalida,
    int TokensTotales,
    decimal? CostoEstimado
);