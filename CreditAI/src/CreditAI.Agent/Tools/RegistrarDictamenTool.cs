using System.Text.Json;
using CreditAI.Agent.Models;
using CreditAI.Agent.Observability;
using CreditAI.Domain.Entities;
using CreditAI.Domain.Enums;

namespace CreditAI.Agent.Tools;

public class RegistrarDictamenTool
{
    private readonly IDictamenRepository _dictamenRepository;
    private readonly IIndicadorRepository _indicadorRepository;
    private readonly IPoliticaRepository _politicaRepository;
    private readonly AgentRunTracker _tracker;
    private readonly AgentExecutionContext _executionContext;

    public RegistrarDictamenTool(
        IDictamenRepository dictamenRepository,
        IIndicadorRepository indicadorRepository,
        IPoliticaRepository politicaRepository,
        AgentRunTracker tracker,
        AgentExecutionContext executionContext)
    {
        _dictamenRepository = dictamenRepository;
        _indicadorRepository = indicadorRepository;
        _politicaRepository = politicaRepository;
        _tracker = tracker;
        _executionContext = executionContext;
    }
    public async Task<Dictamen> EjecutarAsync(
        Guid idSolicitud,
        Guid claveIdempotencia,
        DictamenAgentResponse response,
        decimal? montoMaximoPolitica,
        CancellationToken cancellationToken = default)
    {
        var stopwatch =
            System.Diagnostics.Stopwatch.StartNew();

        try
        {
            // ----------------------------------
            // TU IMPLEMENTACIÓN ACTUAL
            // ----------------------------------

            var existente =
                await _dictamenRepository
                    .ObtenerPorClaveIdempotenciaAsync(
                        claveIdempotencia,
                        cancellationToken);

            if (existente is not null)
            {
                stopwatch.Stop();

                await RegistrarToolCallAsync(
                    idSolicitud,
                    claveIdempotencia,
                    existente,
                    true,
                    null,
                    stopwatch.ElapsedMilliseconds,
                    cancellationToken);

                return existente;
            }

            var indicadores =
                await _indicadorRepository
                    .ObtenerPorSolicitudAsync(
                        idSolicitud,
                        cancellationToken);

            if (indicadores is null)
            {
                throw new InvalidOperationException(
                    "No existen indicadores calculados para la solicitud.");
            }

            var dictamen = new Dictamen
            {
                IdDictamen =
                    Guid.NewGuid(),

                IdSolicitud =
                    idSolicitud,

                Decision =
                    ConvertirDecision(
                        response.Decision),

                MontoRecomendado =
                    response.MontoRecomendado,

                PlazoRecomendadoMeses =
                    response.PlazoRecomendadoMeses,

                NivelRiesgo =
                    ConvertirNivelRiesgo(
                        response.NivelRiesgo),

                RequiereAutorizacionHumana =
                    response.RequiereAutorizacionHumana,

                Estado =
                    DeterminarEstado(
                        response),

                Confianza =
                    response.Confianza,

                Motivos =
                    JsonDocument.Parse(
                        JsonSerializer.Serialize(
                            response.Motivos)),

                RazonEndeudamiento =
                    indicadores.RazonEndeudamiento,

                MargenNeto =
                    indicadores.MargenNeto,

                CoberturaServicioDeuda =
                    indicadores.CoberturaServicioDeuda,

                RelacionMontoVentas =
                    indicadores.RelacionMontoVentas,

                AntiguedadMeses =
                    indicadores.AntiguedadMeses,

                MontoMaximoPolitica =
                    montoMaximoPolitica,

                ClaveIdempotencia =
                    claveIdempotencia,

                CreadoEn =
                    DateTimeOffset.UtcNow,

                ActualizadoEn =
                    DateTimeOffset.UtcNow
            };


            foreach (var politicaResponse in response.Politicas)
            {
                var politica =
                    await _politicaRepository.ObtenerPorIdAsync(
                        politicaResponse.IdPolitica,
                        cancellationToken);

                if (politica is null)
                {
                    continue;
                }

                if (!string.Equals(
                    politica.Seccion,
                    politicaResponse.Seccion,
                    StringComparison.Ordinal))
                {
                    continue;
                }

                if (!string.Equals(
                    politica.Texto,
                    politicaResponse.TextoLiteral,
                    StringComparison.Ordinal))
                {
                    continue;
                }

                dictamen.Politicas.Add(
                    new DictamenPolitica
                    {
                        Id =
                            Guid.NewGuid(),

                        IdDictamen =
                            dictamen.IdDictamen,

                        IdPolitica =
                            politica.IdPolitica,

                        Seccion =
                            politica.Seccion,

                        TextoLiteral =
                            politica.Texto,

                        Resultado =
                            politicaResponse.Resultado,

                        Justificacion =
                            politicaResponse.Justificacion,

                        CreadoEn =
                            DateTimeOffset.UtcNow
                    });
            }
            // Tu lógica actual para DictamenPoliticas...

            await _dictamenRepository.GuardarAsync(
                dictamen,
                cancellationToken);

            // ----------------------------------
            // OBSERVABILIDAD
            // ----------------------------------

            stopwatch.Stop();

            await RegistrarToolCallAsync(
                idSolicitud,
                claveIdempotencia,
                new
                {
                    dictamen.IdDictamen,
                    dictamen.Decision,
                    dictamen.Estado,
                    dictamen.MontoRecomendado
                },
                true,
                null,
                stopwatch.ElapsedMilliseconds,
                cancellationToken);

            return dictamen;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            await RegistrarToolCallAsync(
                idSolicitud,
                claveIdempotencia,
                null,
                false,
                ex.Message,
                stopwatch.ElapsedMilliseconds,

                // cuidado con RequestAborted si ya se canceló
                cancellationToken.IsCancellationRequested
                    ? CancellationToken.None
                    : cancellationToken);

            throw;
        }
    }
    private static DecisionDictamen ConvertirDecision(
        string decision)
    {
        return decision.ToUpperInvariant() switch
        {
            "APROBADO" =>
                DecisionDictamen.Aprobado,

            "RECHAZADO" =>
                DecisionDictamen.Rechazado,

            "ESCALADO_A_COMITE" =>
                DecisionDictamen.EscaladoAComite,

            _ =>
                DecisionDictamen.EscaladoAComite
        };
    }

    private static NivelRiesgo ConvertirNivelRiesgo(
        string nivel)
    {
        return nivel.ToUpperInvariant() switch
        {
            "BAJO" =>
                NivelRiesgo.Bajo,

            "MEDIO" =>
                NivelRiesgo.Medio,

            "ALTO" =>
                NivelRiesgo.Alto,

            _ =>
                NivelRiesgo.Medio
        };
    }

    private static EstadoDictamen DeterminarEstado(
        DictamenAgentResponse response)
    {
        if (response.RequiereAutorizacionHumana)
        {
            return EstadoDictamen.PendienteAutorizacion;
        }

        return EstadoDictamen.Borrador;
    }

    private async Task RegistrarToolCallAsync(
    Guid idSolicitud,
    Guid claveIdempotencia,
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
            "registrar_dictamen",
            new
            {
                idSolicitud,
                claveIdempotencia
            },
            resultado,
            exitoso,
            latenciaMs,
            error,
            cancellationToken);
    }
}