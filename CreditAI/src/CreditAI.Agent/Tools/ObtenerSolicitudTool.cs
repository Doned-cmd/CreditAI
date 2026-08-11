using System.Diagnostics;
using CreditAI.Agent.Observability;
using CreditAI.Application.Indicadores;
using CreditAI.Application.Interfaces;

namespace CreditAI.Agent.Tools;

public class ObtenerSolicitudTool
{
    private readonly ISolicitudRepository _repository;
    private readonly AgentRunTracker _tracker;
    private readonly AgentExecutionContext _executionContext;

    public ObtenerSolicitudTool(
        ISolicitudRepository repository,
        AgentRunTracker tracker,
        AgentExecutionContext executionContext)
    {
        _repository = repository;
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
            var solicitud =
                await _repository.ObtenerPorIdAsync(
                    idSolicitud,
                    cancellationToken);

            object resultado;

            if (solicitud is null)
            {
                resultado = new
                {
                    exitoso = false,
                    error =
                        $"No existe la solicitud {idSolicitud}."
                };
            }
            else
            {
                resultado = new
                {
                    exitoso = true,

                    solicitud = new
                    {
                        idSolicitud =
                            solicitud.IdSolicitud,

                        nombreEmpresa =
                            solicitud.NombreEmpresa,

                        sector =
                            solicitud.Sector.ToString(),

                        mesesOperacion =
                            solicitud.MesesOperacion,

                        montoSolicitado =
                            solicitud.MontoSolicitado,

                        plazoMeses =
                            solicitud.PlazoMeses,

                        destinoFondos =
                            solicitud.DestinoFondos,

                        ventasAnuales =
                            solicitud.VentasAnuales,

                        utilidadNeta =
                            solicitud.UtilidadNeta,

                        activosTotales =
                            solicitud.ActivosTotales,

                        pasivosTotales =
                            solicitud.PasivosTotales,

                        deudaVigenteAnual =
                            solicitud.DeudaVigenteAnual,

                        scoreHistorial =
                            solicitud.ScoreHistorial,

                        garantiaOfrecida =
                            solicitud.GarantiaOfrecida.ToString()
                    }
                };
            }

            stopwatch.Stop();

            await RegistrarToolCallAsync(
                "obtener_solicitud",
                new
                {
                    idSolicitud
                },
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

            await RegistrarToolCallAsync(
                "obtener_solicitud",
                new
                {
                    idSolicitud
                },
                null,
                false,
                ex.Message,
                stopwatch.ElapsedMilliseconds,
                cancellationToken);

            throw;
        }
    }

    private async Task RegistrarToolCallAsync(
        string nombre,
        object argumentos,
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
            nombre,
            argumentos,
            resultado,
            exitoso,
            latenciaMs,
            error,
            cancellationToken);
    }
 
}