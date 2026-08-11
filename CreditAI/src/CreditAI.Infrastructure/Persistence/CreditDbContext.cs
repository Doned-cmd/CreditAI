using CreditAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreditAI.Infrastructure.Persistence;

public class CreditDbContext : DbContext
{
    public CreditDbContext(
        DbContextOptions<CreditDbContext> options)
        : base(options)
    {
    }

    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();

    public DbSet<IndicadoresSolicitud> IndicadoresSolicitudes =>
        Set<IndicadoresSolicitud>();

    public DbSet<Politica> Politicas => Set<Politica>();

    public DbSet<Dictamen> Dictamenes => Set<Dictamen>();

    public DbSet<DictamenPolitica> DictamenPoliticas =>
        Set<DictamenPolitica>();

    public DbSet<AgentRun> AgentRuns => Set<AgentRun>();

    public DbSet<ToolCall> ToolCalls => Set<ToolCall>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CreditDbContext).Assembly);
    }
}