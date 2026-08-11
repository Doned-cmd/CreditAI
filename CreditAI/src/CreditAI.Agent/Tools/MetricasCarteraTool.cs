using CreditAI.Agent.Observability;
using CreditAI.Application.Interfaces;

namespace CreditAI.Agent.Tools;

public class MetricasCarteraTool
{
    private readonly IMetricasCarteraRepository _repository;
    private readonly AgentRunTracker _tracker;
    private readonly AgentExecutionContext _executionContext;

    public MetricasCarteraTool(
    IMetricasCarteraRepository repository,
    AgentRunTracker tracker,
    AgentExecutionContext executionContext)
    {
        _repository = repository;
        _tracker = tracker;
        _executionContext = executionContext;
    }

    public async Task<object> EjecutarAsync(
        CancellationToken cancellationToken = default)
    {
        var stopwatch =
            System.Diagnostics.Stopwatch.StartNew();

        try
        {
            var metricas =
                await _repository.ObtenerAsync(
                    cancellationToken);

            var porcentajeAutorizacion =
                metricas.TotalDictamenes == 0
                    ? 0
                    : decimal.Round(
                        (decimal)metricas
                            .RequierenAutorizacionHumana /
                        metricas.TotalDictamenes *
                        100m,
                        2);

            var resultado = new
            {
                exitoso = true,

                metricas.TotalSolicitudes,
                metricas.TotalDictamenes,

                decisiones = new
                {
                    aprobados =
                        metricas.Aprobados,

                    rechazados =
                        metricas.Rechazados,

                    escaladosComite =
                        metricas.EscaladosComite
                },

                riesgos = new
                {
                    bajo =
                        metricas.RiesgoBajo,

                    medio =
                        metricas.RiesgoMedio,

                    alto =
                        metricas.RiesgoAlto
                },

                autorizacionHumana = new
                {
                    total =
                        metricas
                            .RequierenAutorizacionHumana,

                    porcentaje =
                        porcentajeAutorizacion
                },

                montos = new
                {
                    solicitadoPromedio =
                        metricas
                            .MontoSolicitadoPromedio,

                    recomendadoPromedio =
                        metricas
                            .MontoRecomendadoPromedio
                }
            };

            stopwatch.Stop();

            await RegistrarAsync(
                resultado,
                true,
                null,
                stopwatch.ElapsedMilliseconds,
                cancellationToken);

            return resultado;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            await RegistrarAsync(
                null,
                false,
                ex.Message,
                stopwatch.ElapsedMilliseconds,
                cancellationToken);

            throw;
        }
    }

    private async Task RegistrarAsync(
        object? resultado,
        bool exitoso,
        string? error,
        long latenciaMs,
        CancellationToken cancellationToken)
    {
        if (_executionContext.IdRun is null)
        {
            return;
        }

        await _tracker.RegistrarToolCallAsync(
            _executionContext.IdRun.Value,
            _executionContext.SiguienteSecuencia(),
            "metricas_cartera",
            new { },
            resultado,
            exitoso,
            latenciaMs,
            error,
            cancellationToken);
    }

}