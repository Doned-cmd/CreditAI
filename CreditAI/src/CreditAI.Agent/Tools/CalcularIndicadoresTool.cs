using System.Diagnostics;
using CreditAI.Agent.Observability;
using CreditAI.Application.Indicadores.Interfaces;

namespace CreditAI.Agent.Tools;

public class CalcularIndicadoresTool
{
    private readonly IProcesarIndicadoresService _service;
    private readonly AgentRunTracker _tracker;
    private readonly AgentExecutionContext _executionContext;

    public CalcularIndicadoresTool(
        IProcesarIndicadoresService service,
        AgentRunTracker tracker,
        AgentExecutionContext executionContext)
    {
        _service = service;
        _tracker = tracker;
        _executionContext = executionContext;
    }

    public async Task<object> EjecutarAsync(
        Guid idSolicitud,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var indicadores =
                await _service.ProcesarAsync(
                    idSolicitud,
                    cancellationToken);

            var resultado = new
            {
                exitoso = true,

                indicadores = new
                {
                    indicadores.IdSolicitud,
                    indicadores.RazonEndeudamiento,
                    indicadores.MargenNeto,
                    indicadores.CoberturaServicioDeuda,
                    indicadores.RelacionMontoVentas,
                    indicadores.AntiguedadMeses,
                    indicadores.CuotaMensualEstimada,
                    indicadores.CuotaAnualEstimada,
                    indicadores.DatosCompletos,

                    inconsistencias =
                        indicadores.Inconsistencias.RootElement
                }
            };

            stopwatch.Stop();

            await RegistrarAsync(
                idSolicitud,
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
                idSolicitud,
                null,
                false,
                ex.Message,
                stopwatch.ElapsedMilliseconds,
                cancellationToken);

            throw;
        }
    }

    private async Task RegistrarAsync(
        Guid idSolicitud,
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
            "calcular_indicadores",
            new
            {
                idSolicitud
            },
            resultado,
            exitoso,
            latenciaMs,
            error,
            cancellationToken);
    }
}