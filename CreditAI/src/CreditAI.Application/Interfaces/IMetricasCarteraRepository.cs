using CreditAI.Domain.Models;

namespace CreditAI.Application.Interfaces;

public interface IMetricasCarteraRepository
{
    Task<MetricasCartera> ObtenerAsync(
        CancellationToken cancellationToken = default);
}