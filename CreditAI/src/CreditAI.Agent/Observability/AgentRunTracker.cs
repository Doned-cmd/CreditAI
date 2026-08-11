using System.Text.Json;
using CreditAI.Application.Interfaces;
using CreditAI.Domain.Entities;
using CreditAI.Domain.Enums;

namespace CreditAI.Agent.Observability;

public class AgentRunTracker
{
    private readonly IAgentRunRepository _repository;

    public AgentRunTracker(
        IAgentRunRepository repository)
    {
        _repository = repository;
    }

    public async Task<AgentRun> IniciarAsync(
        Guid? idSolicitud,
        string promptVersion,
        string modelo,
        CancellationToken cancellationToken = default)
    {
        var run = new AgentRun
        {
            IdRun = Guid.NewGuid(),
            IdSolicitud = idSolicitud,
            SessionId = Guid.NewGuid(),
            PromptVersion = promptVersion,
            Modelo = modelo,
            Estado = EstadoAgentRun.EnProceso,
            TokensEntrada = 0,
            TokensSalida = 0,
            IniciadoEn = DateTimeOffset.UtcNow
        };

        await _repository.CrearAsync(
            run,
            cancellationToken);

        return run;
    }

    public async Task RegistrarToolCallAsync(
        Guid idRun,
        int secuencia,
        string nombreTool,
        object argumentos,
        object? resultado,
        bool exitoso,
        long? latenciaMs,
        string? error = null,
        CancellationToken cancellationToken = default)
    {
        var toolCall = new ToolCall
        {
            IdToolCall = Guid.NewGuid(),
            IdRun = idRun,
            Secuencia = secuencia,
            NombreTool = nombreTool,

            Argumentos = JsonDocument.Parse(
                JsonSerializer.Serialize(argumentos)),

            Resultado = resultado is null
                ? null
                : JsonDocument.Parse(
                    JsonSerializer.Serialize(resultado)),

            Exitoso = exitoso,
            Error = error,
            LatenciaMs = latenciaMs,
            EjecutadoEn = DateTimeOffset.UtcNow
        };

        await _repository.AgregarToolCallAsync(
            toolCall,
            cancellationToken);
    }

    public async Task CompletarAsync(
        AgentRun run,
        AgentUsageInfo usage,
        long latenciaMs,
        CancellationToken cancellationToken = default)
    {
        run.Estado =
            EstadoAgentRun.Completado;

        run.TokensEntrada =
            usage.TokensEntrada;

        run.TokensSalida =
            usage.TokensSalida;

        run.CostoEstimado =
            usage.CostoEstimado;

        run.LatenciaMs =
            latenciaMs;

        run.FinalizadoEn =
            DateTimeOffset.UtcNow;

        await _repository.ActualizarAsync(
            run,
            cancellationToken);
    }

    public async Task ErrorAsync(
        AgentRun run,
        Exception exception,
        long latenciaMs,
        CancellationToken cancellationToken = default)
    {
        run.Estado =
            EstadoAgentRun.Error;

        run.Error =
            exception.Message;

        run.LatenciaMs =
            latenciaMs;

        run.FinalizadoEn =
            DateTimeOffset.UtcNow;

        await _repository.ActualizarAsync(
            run,
            cancellationToken);
    }

    public async Task ActualizarAsync(
        AgentRun run,
        CancellationToken cancellationToken = default)
    {
        await _repository.ActualizarAsync(
            run,
            cancellationToken);
    }
}