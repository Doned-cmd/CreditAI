namespace CreditAI.Domain.Models;

public sealed record MetricasCartera(
    int TotalSolicitudes,
    int TotalDictamenes,
    int Aprobados,
    int Rechazados,
    int EscaladosComite,
    int RiesgoBajo,
    int RiesgoMedio,
    int RiesgoAlto,
    int RequierenAutorizacionHumana,
    decimal? MontoSolicitadoPromedio,
    decimal? MontoRecomendadoPromedio
);