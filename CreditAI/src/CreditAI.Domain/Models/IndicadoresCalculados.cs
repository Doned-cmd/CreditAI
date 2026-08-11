namespace CreditAI.Domain.Models;

public sealed record IndicadoresCalculados(
    decimal? RazonEndeudamiento,
    decimal? MargenNeto,
    decimal? CoberturaServicioDeuda,
    decimal? RelacionMontoVentas,
    int AntiguedadMeses,
    decimal? CuotaMensualEstimada,
    decimal? CuotaAnualEstimada,
    bool DatosCompletos,
    IReadOnlyCollection<string> Inconsistencias
);