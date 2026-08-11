using CreditAI.Application.Common;
using CreditAI.Domain.Entities;

namespace CreditAI.Application.Interfaces;

public interface ISolicitudRepository
{
    Task<Solicitud?> ObtenerPorIdAsync(
        Guid idSolicitud,
        CancellationToken cancellationToken = default);

    Task<PagedResult<Solicitud>> ObtenerPaginadasAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken = default);

    
}