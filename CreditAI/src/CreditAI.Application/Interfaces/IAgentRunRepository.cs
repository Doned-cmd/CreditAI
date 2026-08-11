using CreditAI.Domain.Entities;

public interface IAgentRunRepository
{
    Task CrearAsync(
        AgentRun run,
        CancellationToken cancellationToken = default);

    Task ActualizarAsync(
        AgentRun run,
        CancellationToken cancellationToken = default);

    Task AgregarToolCallAsync(
        ToolCall toolCall,
        CancellationToken cancellationToken = default);

    Task<AgentRun?> ObtenerPorIdAsync(
        Guid idRun,
        CancellationToken cancellationToken = default);
}