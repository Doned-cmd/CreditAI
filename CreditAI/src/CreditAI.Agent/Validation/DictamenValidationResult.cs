namespace CreditAI.Agent.Validation;

public sealed record DictamenValidationResult(
    bool EsValido,
    IReadOnlyCollection<string> Errores
);