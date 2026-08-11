using CreditAI.Domain.Entities;

namespace CreditAI.Application.Indicadores.Interfaces;

public interface IProcesarIndicadoresService
{
    Task<IndicadoresSolicitud> ProcesarAsync(
        Guid idSolicitud,
        CancellationToken cancellationToken = default);
}