using CreditAI.Domain.Entities;

public interface IPoliticaRepository
{
    Task<IReadOnlyCollection<Politica>> ObtenerActivasAsync(
        CancellationToken cancellationToken = default);

    Task<Politica?> ObtenerPorIdAsync(
        string idPolitica,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Politica>> BuscarAsync(
        string? texto,
        string? categoria,
        CancellationToken cancellationToken = default);
}