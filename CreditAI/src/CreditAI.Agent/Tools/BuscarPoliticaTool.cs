using System.Diagnostics;
using CreditAI.Agent.Observability;
using CreditAI.Application.Interfaces;

namespace CreditAI.Agent.Tools;

public class BuscarPoliticaTool
{
    private readonly IPoliticaRepository _repository;
    private readonly AgentRunTracker _tracker;
    private readonly AgentExecutionContext _executionContext;

    public BuscarPoliticaTool(
        IPoliticaRepository repository,
        AgentRunTracker tracker,
        AgentExecutionContext executionContext)
    {
        _repository = repository;
        _tracker = tracker;
        _executionContext = executionContext;
    }

    public async Task<object> EjecutarAsync(
        string? texto,
        string? categoria,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var politicas =
                await _repository.BuscarAsync(
                    texto,
                    categoria,
                    cancellationToken);

            var resultado = new
            {
                exitoso = true,

                total = politicas.Count,

                politicas =
                    politicas.Select(p => new
                    {
                        idPolitica =
                            p.IdPolitica,

                        seccion =
                            p.Seccion,

                        categoria =
                            p.Categoria,

                        tipo =
                            p.Tipo.ToString(),

                        textoLiteral =
                            p.Texto,

                        severidad =
                            p.Severidad,

                        version =
                            p.Version,

                        modificaPoliticaId =
                            p.ModificaPoliticaId
                    })
                    .ToList()
            };

            stopwatch.Stop();

            await RegistrarAsync(
                texto,
                categoria,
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
                texto,
                categoria,
                null,
                false,
                ex.Message,
                stopwatch.ElapsedMilliseconds,
                cancellationToken);

            throw;
        }
    }

    private async Task RegistrarAsync(
        string? texto,
        string? categoria,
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
            "buscar_politica",
            new
            {
                texto,
                categoria
            },
            resultado,
            exitoso,
            latenciaMs,
            error,
            cancellationToken);
    }
}