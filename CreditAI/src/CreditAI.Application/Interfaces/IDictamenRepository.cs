using CreditAI.Application.Common;
using CreditAI.Domain.Entities;

public interface IDictamenRepository
{
    Task<Dictamen?> ObtenerPorIdAsync(
        Guid idDictamen,
        CancellationToken cancellationToken = default);

    Task<Dictamen?> ObtenerPorClaveIdempotenciaAsync(
        Guid claveIdempotencia,
        CancellationToken cancellationToken = default);

    Task GuardarAsync(
        Dictamen dictamen,
        CancellationToken cancellationToken = default);

    Task ActualizarAsync(
        Dictamen dictamen,
        CancellationToken cancellationToken = default);

    Task<Dictamen?> ObtenerParaActualizarAsync(
        Guid idDictamen,
        CancellationToken cancellationToken = default);

    Task<PagedResult<Dictamen>> ObtenerPaginadosAsync(
    int page,
    int pageSize,
    CancellationToken cancellationToken = default);
}