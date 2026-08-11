using CreditAI.Application.Interfaces;
using CreditAI.Domain.Enums;
using CreditAI.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CreditAI.Infrastructure.Persistence.Repositories;

public class MetricasCarteraRepository
    : IMetricasCarteraRepository
{
    private readonly CreditDbContext _context;

    public MetricasCarteraRepository(
        CreditDbContext context)
    {
        _context = context;
    }

    public async Task<MetricasCartera> ObtenerAsync(
        CancellationToken cancellationToken = default)
    {
        var totalSolicitudes =
            await _context.Solicitudes
                .AsNoTracking()
                .CountAsync(cancellationToken);

        var totalDictamenes =
            await _context.Dictamenes
                .AsNoTracking()
                .CountAsync(cancellationToken);

        var aprobados =
            await _context.Dictamenes
                .AsNoTracking()
                .CountAsync(
                    x => x.Decision == DecisionDictamen.Aprobado,
                    cancellationToken);

        var rechazados =
            await _context.Dictamenes
                .AsNoTracking()
                .CountAsync(
                    x => x.Decision == DecisionDictamen.Rechazado,
                    cancellationToken);

        var escalados =
            await _context.Dictamenes
                .AsNoTracking()
                .CountAsync(
                    x => x.Decision == DecisionDictamen.EscaladoAComite,
                    cancellationToken);

        var riesgoBajo =
            await _context.Dictamenes
                .AsNoTracking()
                .CountAsync(
                    x => x.NivelRiesgo == NivelRiesgo.Bajo,
                    cancellationToken);

        var riesgoMedio =
            await _context.Dictamenes
                .AsNoTracking()
                .CountAsync(
                    x => x.NivelRiesgo == NivelRiesgo.Medio,
                    cancellationToken);

        var riesgoAlto =
            await _context.Dictamenes
                .AsNoTracking()
                .CountAsync(
                    x => x.NivelRiesgo == NivelRiesgo.Alto,
                    cancellationToken);

        var requierenAutorizacion =
            await _context.Dictamenes
                .AsNoTracking()
                .CountAsync(
                    x => x.RequiereAutorizacionHumana,
                    cancellationToken);

        var montoSolicitadoPromedio =
            await _context.Solicitudes
                .AsNoTracking()
                .Select(x => (decimal?)x.MontoSolicitado)
                .AverageAsync(cancellationToken);

        var montoRecomendadoPromedio =
            await _context.Dictamenes
                .AsNoTracking()
                .Where(x => x.MontoRecomendado != null)
                .Select(x => x.MontoRecomendado)
                .AverageAsync(cancellationToken);

        return new MetricasCartera(
            totalSolicitudes,
            totalDictamenes,
            aprobados,
            rechazados,
            escalados,
            riesgoBajo,
            riesgoMedio,
            riesgoAlto,
            requierenAutorizacion,
            montoSolicitadoPromedio,
            montoRecomendadoPromedio
        );
    }
}