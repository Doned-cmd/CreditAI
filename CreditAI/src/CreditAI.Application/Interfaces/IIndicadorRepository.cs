using CreditAI.Domain.Entities;

public interface IIndicadorRepository
{
    Task GuardarAsync(
        IndicadoresSolicitud indicadores,
        CancellationToken cancellationToken = default);

    Task<IndicadoresSolicitud?> ObtenerPorSolicitudAsync(
        Guid idSolicitud,
        CancellationToken cancellationToken = default);
}