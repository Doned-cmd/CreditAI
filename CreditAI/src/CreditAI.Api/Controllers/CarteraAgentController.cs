using System.Diagnostics;
using System.Text;
using CreditAI.Agent.Agents;
using CreditAI.Agent.Observability;
using CreditAI.Api.Contracts.Responses;
using CreditAI.Api.Helpers;
using CreditAI.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CreditAI.Api.Controllers;

[ApiController]
[Route("api/agent/cartera")]
public class CarteraAgentController : ControllerBase
{
    private readonly PortfolioMetricsAgent _portfolioMetricsAgent;
    private readonly AgentRunTracker _runTracker;
    private readonly AgentExecutionContext _executionContext;

    public CarteraAgentController(
        PortfolioMetricsAgent portfolioMetricsAgent,
        AgentRunTracker runTracker,
        AgentExecutionContext executionContext)
    {
        _portfolioMetricsAgent =
            portfolioMetricsAgent;

        _runTracker =
            runTracker;

        _executionContext =
            executionContext;
    }

    [HttpPost("consultar")]
    public async Task<IActionResult> Consultar(
        [FromBody] ConsultarCarteraRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(
            request.Pregunta))
        {
            return BadRequest(new
            {
                error =
                    "Debe proporcionar una pregunta."
            });
        }

        var stopwatch =
            Stopwatch.StartNew();

        var run =
            await _runTracker.IniciarAsync(
                idSolicitud: null,
                promptVersion: "cartera-1.0",
                modelo: "openrouter/free",
                cancellationToken);

        _executionContext.Iniciar(
            run.IdRun,
            run.SessionId);

        try
        {
            var agent =
                _portfolioMetricsAgent.Crear();

            var response =
                await agent.RunAsync(
                    request.Pregunta,
                    cancellationToken:
                        cancellationToken);

            stopwatch.Stop();

            var usage =
                new AgentUsageInfo(
                    TokensEntrada: 0,
                    TokensSalida: 0,
                    TokensTotales: 0,
                    CostoEstimado: 0m);

            await _runTracker.CompletarAsync(
                run,
                usage,
                stopwatch.ElapsedMilliseconds,
                cancellationToken);

            return Ok(new
            {
                idRun =
                    run.IdRun,

                respuesta =
                    response.Text
            });
        }
        catch (OperationCanceledException)
        {
            stopwatch.Stop();

            run.Estado =
                CreditAI.Domain.Enums
                    .EstadoAgentRun.Cancelado;

            run.LatenciaMs =
                stopwatch.ElapsedMilliseconds;

            run.FinalizadoEn =
                DateTimeOffset.UtcNow;

            await _runTracker.ActualizarAsync(
                run,
                CancellationToken.None);

            return StatusCode(
                499,
                new
                {
                    error =
                        "La consulta fue cancelada."
                });
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            await _runTracker.ErrorAsync(
                run,
                ex,
                stopwatch.ElapsedMilliseconds,
                CancellationToken.None);

            return StatusCode(
                StatusCodes.Status502BadGateway,
                new
                {
                    error =
                        "No fue posible consultar las métricas de cartera.",

                    detalle =
                        ex.Message
                });
        }
        finally
        {
            _executionContext.Limpiar();
        }
    }

    [HttpPost("consultar-stream")]
    public async Task ConsultarStream(
    [FromBody] ConsultarCarteraRequest request)
    {
        var ct = HttpContext.RequestAborted;

        Response.StatusCode = StatusCodes.Status200OK;
        Response.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers.Connection = "keep-alive";

        if (string.IsNullOrWhiteSpace(request.Pregunta))
        {
            await SseWriter.WriteAsync(
                Response,
                "error",
                new
                {
                    codigo = "PREGUNTA_REQUERIDA",
                    mensaje = "Debe proporcionar una pregunta."
                },
                ct);

            return;
        }

        var stopwatch = Stopwatch.StartNew();

        var run =
            await _runTracker.IniciarAsync(
                idSolicitud: null,
                promptVersion: "cartera-1.0",
                modelo: "openrouter/free",
                ct);

        _executionContext.Iniciar(
            run.IdRun,
            run.SessionId);

        try
        {
            await SseWriter.WriteAsync(
                Response,
                "iniciado",
                new
                {
                    run.IdRun,
                    run.SessionId
                },
                ct);

            var agent =
                _portfolioMetricsAgent.Crear();

            var contenidoCompleto =
                new StringBuilder();

            await foreach (
                var update in agent.RunStreamingAsync(
                    request.Pregunta,
                    session: null,
                    options: null,
                    cancellationToken: ct))
            {
                ct.ThrowIfCancellationRequested();

                if (string.IsNullOrEmpty(update.Text))
                {
                    continue;
                }

                contenidoCompleto.Append(
                    update.Text);

                await SseWriter.WriteAsync(
                    Response,
                    "token",
                    new
                    {
                        contenido = update.Text
                    },
                    ct);
            }

            stopwatch.Stop();

            var usage =
                new AgentUsageInfo(
                    TokensEntrada: 0,
                    TokensSalida: 0,
                    TokensTotales: 0,
                    CostoEstimado: 0m);

            await _runTracker.CompletarAsync(
                run,
                usage,
                stopwatch.ElapsedMilliseconds,
                ct);

            await SseWriter.WriteAsync(
                Response,
                "completado",
                new
                {
                    idRun = run.IdRun,
                    respuesta = contenidoCompleto.ToString()
                },
                ct);
        }
        catch (OperationCanceledException)
        {
            stopwatch.Stop();

            run.Estado =
                EstadoAgentRun.Cancelado;

            run.LatenciaMs =
                stopwatch.ElapsedMilliseconds;

            run.FinalizadoEn =
                DateTimeOffset.UtcNow;

            await _runTracker.ActualizarAsync(
                run,
                CancellationToken.None);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            await _runTracker.ErrorAsync(
                run,
                ex,
                stopwatch.ElapsedMilliseconds,
                CancellationToken.None);

            if (!HttpContext.RequestAborted.IsCancellationRequested)
            {
                await SseWriter.WriteAsync(
                    Response,
                    "error",
                    new
                    {
                        codigo = "CARTERA_AGENT_ERROR",
                        mensaje = ex.Message
                    },
                    CancellationToken.None);
            }
        }
        finally
        {
            _executionContext.Limpiar();
        }
    }
}