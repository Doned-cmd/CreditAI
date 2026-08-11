using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CreditAI.Agent.Agents;
using CreditAI.Agent.Models;
using CreditAI.Agent.Observability;
using CreditAI.Agent.Tools;
using CreditAI.Agent.Validation;
using CreditAI.Api.Helpers;
using CreditAI.Domain.Entities;
using CreditAI.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CreditAI.Api.Controllers;

[ApiController]
[Route("api/agent")]
public class AgentController : ControllerBase
{
    private readonly CreditAnalysisAgent _agentFactory;
    private readonly DictamenGuardrailValidator _validator;
    private readonly RegistrarDictamenTool _registrarDictamenTool;
    private readonly AgentRunTracker _runTracker;
    private readonly AgentExecutionContext _executionContext;
    private readonly IModelCostCalculator _costCalculator;

    public AgentController(
        CreditAnalysisAgent agentFactory,
        DictamenGuardrailValidator validator,
        RegistrarDictamenTool registrarDictamenTool,
        AgentRunTracker runTracker,
        AgentExecutionContext executionContext,
        IModelCostCalculator costCalculator)
    {
        _agentFactory = agentFactory;
        _validator = validator;
        _registrarDictamenTool = registrarDictamenTool;
        _runTracker = runTracker;
        _executionContext = executionContext;
        _costCalculator = costCalculator;
    }
    const string modelo = "openrouter/free";

    [HttpPost("analizar/{idSolicitud:guid}")]
    public async Task<IActionResult> Analizar(
        Guid idSolicitud,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var stopwatch =
        System.Diagnostics.Stopwatch.StartNew();
        var run =
        await _runTracker.IniciarAsync(
            idSolicitud,
            promptVersion: "1.0",
            modelo: modelo,
            cancellationToken);

        _executionContext.Iniciar(
            run.IdRun,
            run.SessionId);

        if (string.IsNullOrWhiteSpace(idempotencyKey) ||
            !Guid.TryParse(idempotencyKey, out var claveIdempotencia))
        {
            return BadRequest(new
            {
                error =
                    "Debe enviar un header Idempotency-Key con un GUID válido."
            });
        }
        var agent = _agentFactory.Crear();



        var prompt = $"""
        Realiza el preanálisis completo de la solicitud:

        {idSolicitud}

        Utiliza las herramientas disponibles y entrega únicamente
        el resultado final.
        """;

        try
        {
            var response = await agent.RunAsync(
                prompt,
                cancellationToken: cancellationToken);

            DictamenAgentResponse? dictamen;

            try
            {
                dictamen =
                    JsonSerializer.Deserialize<DictamenAgentResponse>(
                        response.Text,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
            }
            catch (JsonException ex)
            {
                return StatusCode(
                    StatusCodes.Status502BadGateway,
                    new
                    {
                        error =
                            "El agente devolvió una respuesta con formato inválido.",
                        detalle = ex.Message,
                        respuestaOriginal = response.Text
                    });
            }

            if (dictamen is null)
            {
                stopwatch.Stop();

                // Fallback mientras OpenRouter no nos entregue
                // usage de forma confiable.
                var tokensEntrada2 = 0;
                var tokensSalida2 = 0;

                var costo2 =
                    _costCalculator.Calcular(
                        modelo,
                        tokensEntrada2,
                        tokensSalida2);

                var usage2 = new AgentUsageInfo(
                    TokensEntrada: tokensEntrada2,
                    TokensSalida: tokensSalida2,
                    TokensTotales:
                        tokensEntrada2 + tokensSalida2,
                    CostoEstimado: costo2);

                await _runTracker.CompletarAsync(
                    run,
                    usage2,
                    stopwatch.ElapsedMilliseconds,
                    cancellationToken);

                return StatusCode(
                    StatusCodes.Status502BadGateway,
                    new
                    {
                        error =
                            "El agente devolvió una respuesta vacía."
                    });

            }

            // G1 - Validación de políticas y citas
            var g1 =
                await _validator.ValidarG1Async(
                    dictamen,
                    cancellationToken);

            // G2 - Validación de indicadores deterministas
            var g2 =
                await _validator.ValidarG2Async(
                    idSolicitud,
                    cancellationToken);

            // G3 - Validación del monto recomendado
            var g3 =
                await _validator.ValidarG3Async(
                    idSolicitud,
                    dictamen,
                    cancellationToken);

            // G4 - Autorización humana obligatoria
            var g4Aplicado =
                await _validator.AplicarG4Async(
                    idSolicitud,
                    dictamen,
                    cancellationToken);

            var falloGuardrail =
                !g1.EsValido ||
                !g2.EsValido ||
                !g3.EsValido;

            if (falloGuardrail)
            {
                dictamen.Decision =
                    "ESCALADO_A_COMITE";

                dictamen.RequiereAutorizacionHumana =
                    true;
            }

            // Si falla G1 no debemos exponer políticas o motivos
            // generados a partir de citas no verificadas.
            if (!g1.EsValido)
            {
                dictamen.Politicas = [];

                dictamen.Motivos =
                [
                    new MotivoDictamenResponse
                    {
                        Tipo = "POLITICA",
                        Descripcion =
                            "No fue posible validar una o más políticas citadas " +
                            "contra el corpus oficial. Se requiere revisión humana.",
                        IdPolitica = null
                    }
                ];
            }
            else
            {
                dictamen.Motivos ??= [];
            }

            var dictamenGuardado =
                await _registrarDictamenTool.EjecutarAsync(
                    idSolicitud,
                    claveIdempotencia,
                    dictamen,
                    g3.MontoMaximoPermitido,
                    cancellationToken);

            stopwatch.Stop();

            // Fallback mientras OpenRouter no nos entregue
            // usage de forma confiable.
            var tokensEntrada = 0;
            var tokensSalida = 0;

            var costo =
                _costCalculator.Calcular(
                    modelo,
                    tokensEntrada,
                    tokensSalida);

            var usage = new AgentUsageInfo(
                TokensEntrada: tokensEntrada,
                TokensSalida: tokensSalida,
                TokensTotales:
                    tokensEntrada + tokensSalida,
                CostoEstimado: costo);

            await _runTracker.CompletarAsync(
                run,
                usage,
                stopwatch.ElapsedMilliseconds,
                cancellationToken);

            return Ok(new
            {
                dictamen,

                guardrails = new
                {
                    g1 = new
                    {
                        valido = g1.EsValido,
                        errores = g1.Errores
                    },

                    g2 = new
                    {
                        valido = g2.EsValido,
                        errores = g2.Errores
                    },

                    g3 = new
                    {
                        valido = g3.EsValido,
                        errores = g3.Errores
                    },

                    g4 = new
                    {
                        aplicado = g4Aplicado,
                        requiereAutorizacionHumana =
                            dictamen.RequiereAutorizacionHumana
                    }
                }
            });
        }
        catch (System.ClientModel.ClientResultException ex)
            when (ex.Status == 429)
        {
            stopwatch.Stop();

            await _runTracker.ErrorAsync(
                run,
                ex,
                stopwatch.ElapsedMilliseconds,
                cancellationToken);
            return StatusCode(
                StatusCodes.Status429TooManyRequests,
                new
                {
                    error =
                        "El proveedor de IA alcanzó su límite de solicitudes.",
                    detalle =
                        "Intenta nuevamente más tarde o utiliza otro modelo/proveedor."
                });
        }
        catch (ArgumentOutOfRangeException ex)
        {

            stopwatch.Stop();

            await _runTracker.ErrorAsync(
                run,
                ex,
                stopwatch.ElapsedMilliseconds,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status502BadGateway,
                new
                {
                    error =
                        "El proveedor devolvió una respuesta incompatible con el cliente OpenAI.",
                    detalle = ex.Message,
                    recomendacion =
                        "Reintenta la solicitud. El router gratuito puede seleccionar otro proveedor/modelo."
                });
        }
        finally
        {
            _executionContext.Limpiar();
        }
    }

    [HttpPost("test-registrar/{idSolicitud:guid}")]
    public async Task<IActionResult> TestRegistrar(
        Guid idSolicitud,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey) ||
            !Guid.TryParse(idempotencyKey, out var claveIdempotencia))
        {
            return BadRequest(new
            {
                error =
                    "Debe enviar un header Idempotency-Key con un GUID válido."
            });
        }

        var dictamen = new DictamenAgentResponse
        {
            Decision = "ESCALADO_A_COMITE",
            MontoRecomendado = 296769.60m,
            PlazoRecomendadoMeses = 36,
            NivelRiesgo = "MEDIO",
            RequiereAutorizacionHumana = true,
            Confianza = 0.95m,

            Motivos =
            [
                new MotivoDictamenResponse
                {
                    Tipo = "AUTORIZACION",
                    Descripcion =
                        "La operación requiere autorización de comité.",
                    IdPolitica = "POL-6.2"
                }
            ],

            Politicas =
            [
                new PoliticaEvaluadaResponse
                {
                    IdPolitica = "POL-6.2",
                    Seccion = "6.2 Niveles de autorización",
                    TextoLiteral =
                        "Toda operación superior a Q250,000.00 requerirá autorización de comité, independientemente del resultado del análisis financiero.",
                    Resultado = "APLICA",
                    Justificacion =
                        "El monto solicitado supera Q250,000.00."
                }
            ]
        };

        var g1 =
            await _validator.ValidarG1Async(
                dictamen,
                cancellationToken);

        var g2 =
            await _validator.ValidarG2Async(
                idSolicitud,
                cancellationToken);

        var g3 =
            await _validator.ValidarG3Async(
                idSolicitud,
                dictamen,
                cancellationToken);

        var g4 =
            await _validator.AplicarG4Async(
                idSolicitud,
                dictamen,
                cancellationToken);

        var guardrailsValidos =
            g1.EsValido &&
            g2.EsValido &&
            g3.EsValido;

        if (!guardrailsValidos)
        {
            return BadRequest(new
            {
                g1,
                g2,
                g3,
                g4
            });
        }

        var guardado =
            await _registrarDictamenTool.EjecutarAsync(
                idSolicitud,
                claveIdempotencia,
                dictamen,
                g3.MontoMaximoPermitido,
                cancellationToken);

        return Ok(new
        {
            guardado.IdDictamen,
            guardado.Decision,
            guardado.Estado,
            guardado.MontoRecomendado,
            guardado.RequiereAutorizacionHumana
        });
    }


    [HttpPost("analizar-stream/{idSolicitud:guid}")]
    public async Task AnalizarStream(
        Guid idSolicitud,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey)
    {
        // Este token se cancela automáticamente
        // si React/curl/navegador cierra la conexión.
        var ct = HttpContext.RequestAborted;

        Response.StatusCode = StatusCodes.Status200OK;
        Response.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache";
        Response.Headers.Connection = "keep-alive";

        if (string.IsNullOrWhiteSpace(idempotencyKey) ||
            !Guid.TryParse(idempotencyKey, out var claveIdempotencia))
        {
            await SseWriter.WriteAsync(
                Response,
                "error",
                new
                {
                    codigo = "IDEMPOTENCY_KEY_INVALIDA",
                    mensaje =
                        "Debe enviar un Idempotency-Key con un GUID válido."
                },
                ct);

            return;
        }

        var stopwatch =
            System.Diagnostics.Stopwatch.StartNew();

        AgentRun? run = null;

        try
        {
            // ------------------------------------------
            // 1. CREAR AGENT RUN
            // ------------------------------------------

            run = await _runTracker.IniciarAsync(
                idSolicitud,
                promptVersion: "1.0",
                modelo: "openrouter/free",
                ct);

            _executionContext.Iniciar(
                run.IdRun,
                run.SessionId);

            // ------------------------------------------
            // 2. NOTIFICAR AL FRONTEND
            // ------------------------------------------

            await SseWriter.WriteAsync(
                Response,
                "iniciado",
                new
                {
                    run.IdRun,
                    run.SessionId,
                    idSolicitud
                },
                ct);

            // ------------------------------------------
            // 3. CREAR AGENTE
            // ------------------------------------------

            var agent =
                _agentFactory.Crear();

            var prompt = $"""
        Realiza el preanálisis completo de la solicitud:

        {idSolicitud}

        Utiliza las herramientas disponibles y entrega únicamente
        el resultado final estructurado.
        """;

            // Aquí vamos acumulando el JSON completo
            // mientras simultáneamente lo enviamos al frontend.
            var contenidoCompleto =
                new StringBuilder();

            // ------------------------------------------
            // 4. STREAMING DEL AGENTE
            // ------------------------------------------

            await foreach (
                var update in agent.RunStreamingAsync(
                    prompt,
                    session: null,
                    options: null,
                    cancellationToken: ct))
            {
                // En realidad RunStreamingAsync ya recibe ct,
                // pero esto hace explícita la comprobación.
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

            // ------------------------------------------
            // 5. STREAM TERMINADO
            // ------------------------------------------

            var textoFinal =
                contenidoCompleto.ToString();

            DictamenAgentResponse? dictamen;

            try
            {
                dictamen =
                    JsonSerializer.Deserialize<DictamenAgentResponse>(
                        textoFinal,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException(
                    "El agente generó una salida estructurada inválida.",
                    ex);
            }

            if (dictamen is null)
            {
                throw new InvalidOperationException(
                    "El agente no generó un dictamen.");
            }

            // ------------------------------------------
            // 6. GUARDRAILS
            // ------------------------------------------

            var g1 =
                await _validator.ValidarG1Async(
                    dictamen,
                    ct);

            var g2 =
                await _validator.ValidarG2Async(
                    idSolicitud,
                    ct);

            var g3 =
                await _validator.ValidarG3Async(
                    idSolicitud,
                    dictamen,
                    ct);

            var g4Aplicado =
                await _validator.AplicarG4Async(
                    idSolicitud,
                    dictamen,
                    ct);

            if (!g1.EsValido ||
                !g2.EsValido ||
                !g3.EsValido)
            {
                dictamen.Decision =
                    "ESCALADO_A_COMITE";

                dictamen.RequiereAutorizacionHumana =
                    true;
            }

            if (!g1.EsValido)
            {
                dictamen.Politicas = [];

                dictamen.Motivos =
                [
                    new MotivoDictamenResponse
                {
                    Tipo = "POLITICA",

                    Descripcion =
                        "No fue posible validar las políticas citadas " +
                        "contra el corpus oficial. " +
                        "Se requiere revisión humana.",

                    IdPolitica = null
                }
                ];
            }

            // ------------------------------------------
            // 7. ENVIAR RESULTADO DE GUARDRAILS
            // ------------------------------------------

            await SseWriter.WriteAsync(
                Response,
                "guardrails",
                new
                {
                    g1 = new
                    {
                        valido = g1.EsValido,
                        errores = g1.Errores
                    },

                    g2 = new
                    {
                        valido = g2.EsValido,
                        errores = g2.Errores
                    },

                    g3 = new
                    {
                        valido = g3.EsValido,
                        montoMaximoPermitido =
                            g3.MontoMaximoPermitido,
                        errores = g3.Errores
                    },

                    g4 = new
                    {
                        aplicado = g4Aplicado,

                        requiereAutorizacionHumana =
                            dictamen.RequiereAutorizacionHumana
                    }
                },
                ct);

            // ------------------------------------------
            // 8. GUARDAR DICTAMEN
            // ------------------------------------------

            var guardado =
                await _registrarDictamenTool.EjecutarAsync(
                    idSolicitud,
                    claveIdempotencia,
                    dictamen,
                    g3.MontoMaximoPermitido,
                    ct);

            stopwatch.Stop();

            // ------------------------------------------
            // 9. COMPLETAR OBSERVABILIDAD
            // ------------------------------------------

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

            // ------------------------------------------
            // 10. EVENTO FINAL
            // ------------------------------------------

            await SseWriter.WriteAsync(
            Response,
            "completado",
            new
            {
                idRun = run.IdRun,

                dictamen = new
                {
                    guardado.IdDictamen,

                    decision =
                        guardado.Decision.ToString(),

                    estado =
                        guardado.Estado.ToString(),

                    guardado.MontoRecomendado,
                    guardado.PlazoRecomendadoMeses,

                    nivelRiesgo =
                        guardado.NivelRiesgo.ToString(),

                    guardado.RequiereAutorizacionHumana,
                    guardado.Confianza,

                    motivos =
                        dictamen.Motivos,

                    politicas =
                        dictamen.Politicas
                }
            },
            ct);
        }

        // ==============================================
        // CANCELACIÓN
        // ==============================================

        catch (OperationCanceledException)
        {
            stopwatch.Stop();

            if (run is not null)
            {
                run.Estado =
                    EstadoAgentRun.Cancelado;

                run.LatenciaMs =
                    stopwatch.ElapsedMilliseconds;

                run.FinalizadoEn =
                    DateTimeOffset.UtcNow;

                try
                {
                    // MUY IMPORTANTE:
                    // aquí NO usamos ct porque ya está cancelado.
                    await _runTracker.ActualizarAsync(
                        run,
                        CancellationToken.None);
                }
                catch
                {
                    // No dejamos que un error de observabilidad
                    // oculte la cancelación.
                }
            }

            // NO intentamos escribir al Response.
            //
            // El cliente probablemente ya cerró
            // la conexión.
        }

        // ==============================================
        // ERROR NORMAL
        // ==============================================

        catch (Exception ex)
        {
            stopwatch.Stop();

            if (run is not null)
            {
                try
                {

                    await _runTracker.ErrorAsync(
                        run,
                        ex,
                        stopwatch.ElapsedMilliseconds,

                        // Si ocurre un error queremos persistirlo
                        // aunque el request original tenga problemas.
                        CancellationToken.None);
                }
                catch
                {
                }
            }
            Console.WriteLine(ex.ToString());

            // Solo escribimos si el cliente
            // todavía sigue conectado.
            if (!HttpContext.RequestAborted.IsCancellationRequested)
            {
                await SseWriter.WriteAsync(
                    Response,
                    "error",
                    new
                    {
                        codigo = "AGENT_ERROR",
                        mensaje = ex.Message,
                        tipo = ex.GetType().FullName,
                        stackTrace = ex.StackTrace,
                        innerException = ex.InnerException?.Message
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