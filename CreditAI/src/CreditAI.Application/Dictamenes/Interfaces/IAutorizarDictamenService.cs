using CreditAI.Domain.Entities;

namespace CreditAI.Application.Dictamenes.Interfaces;

public interface IAutorizarDictamenService
{
    Task<Dictamen> ConfirmarAsync(
        Guid idDictamen,
        CancellationToken cancellationToken = default);

    Task<Dictamen> RechazarAsync(
        Guid idDictamen,
        CancellationToken cancellationToken = default);
}