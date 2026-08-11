using CreditAI.Application.Dictamenes.Interfaces;
using CreditAI.Application.Interfaces;
using CreditAI.Domain.Entities;
using CreditAI.Domain.Enums;

namespace CreditAI.Application.Dictamenes.Services;

public class AutorizarDictamenService
    : IAutorizarDictamenService
{
    private readonly IDictamenRepository _repository;

    public AutorizarDictamenService(
        IDictamenRepository repository)
    {
        _repository = repository;
    }

    public async Task<Dictamen> ConfirmarAsync(
        Guid idDictamen,
        CancellationToken cancellationToken = default)
    {
        var dictamen =
            await _repository.ObtenerParaActualizarAsync(
                idDictamen,
                cancellationToken);

        if (dictamen is null)
        {
            throw new KeyNotFoundException(
                $"No existe el dictamen '{idDictamen}'.");
        }

        if (dictamen.Estado !=
            EstadoDictamen.PendienteAutorizacion)
        {
            throw new InvalidOperationException(
                "El dictamen no se encuentra pendiente de autorización.");
        }

        dictamen.Estado =
            EstadoDictamen.Confirmado;

        dictamen.ActualizadoEn =
            DateTimeOffset.UtcNow;

        await _repository.ActualizarAsync(
            dictamen,
            cancellationToken);

        return dictamen;
    }

    public async Task<Dictamen> RechazarAsync(
        Guid idDictamen,
        CancellationToken cancellationToken = default)
    {
        var dictamen =
            await _repository.ObtenerParaActualizarAsync(
                idDictamen,
                cancellationToken);

        if (dictamen is null)
        {
            throw new KeyNotFoundException(
                $"No existe el dictamen '{idDictamen}'.");
        }

        if (dictamen.Estado !=
            EstadoDictamen.PendienteAutorizacion)
        {
            throw new InvalidOperationException(
                "El dictamen no se encuentra pendiente de autorización.");
        }

        dictamen.Estado =
            EstadoDictamen.RechazadoPorAnalista;

        dictamen.ActualizadoEn =
            DateTimeOffset.UtcNow;

        await _repository.ActualizarAsync(
            dictamen,
            cancellationToken);

        return dictamen;
    }
}