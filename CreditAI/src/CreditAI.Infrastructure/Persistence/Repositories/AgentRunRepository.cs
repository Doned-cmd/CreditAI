using CreditAI.Application.Interfaces;
using CreditAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreditAI.Infrastructure.Persistence.Repositories;

public class AgentRunRepository : IAgentRunRepository
{
    private readonly CreditDbContext _context;

    public AgentRunRepository(
        CreditDbContext context)
    {
        _context = context;
    }

    public async Task CrearAsync(
        AgentRun run,
        CancellationToken cancellationToken = default)
    {
        await _context.AgentRuns.AddAsync(
            run,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task ActualizarAsync(
        AgentRun run,
        CancellationToken cancellationToken = default)
    {
        _context.AgentRuns.Update(run);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task AgregarToolCallAsync(
        ToolCall toolCall,
        CancellationToken cancellationToken = default)
    {
        await _context.ToolCalls.AddAsync(
            toolCall,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task<AgentRun?> ObtenerPorIdAsync(
            Guid idRun,
            CancellationToken cancellationToken = default)
        {
            return await _context.AgentRuns
                .AsNoTracking()
                .Include(x => x.ToolCalls)
                .FirstOrDefaultAsync(
                    x => x.IdRun == idRun,
                    cancellationToken);
        }
}