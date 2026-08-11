namespace CreditAI.Agent.Validation;

public sealed record G3ValidationResult(
    bool EsValido,
    decimal? MontoMaximoPermitido,
    IReadOnlyCollection<string> Errores
);