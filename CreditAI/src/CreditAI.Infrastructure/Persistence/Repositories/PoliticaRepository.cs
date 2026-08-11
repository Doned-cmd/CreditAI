using CreditAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreditAI.Infrastructure.Persistence.Repositories;

public class PoliticaRepository : IPoliticaRepository
{
    private readonly CreditDbContext _context;

    public PoliticaRepository(CreditDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<Politica>> ObtenerActivasAsync(
        CancellationToken cancellationToken = default)
    {
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);

        return await _context.Politicas
            .AsNoTracking()
            .Where(x =>
                x.Activa &&
                x.VigenteDesde <= hoy &&
                (
                    x.VigenteHasta == null ||
                    x.VigenteHasta >= hoy
                ))
            .OrderBy(x => x.IdPolitica)
            .ToListAsync(cancellationToken);
    }

    public async Task<Politica?> ObtenerPorIdAsync(
        string idPolitica,
        CancellationToken cancellationToken = default)
    {
        return await _context.Politicas
            .AsNoTracking()
            .Include(x => x.Excepciones)
            .FirstOrDefaultAsync(
                x => x.IdPolitica == idPolitica,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<Politica>> BuscarAsync(
        string? texto,
        string? categoria,
        CancellationToken cancellationToken = default)
    {
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);

        var query = _context.Politicas
            .AsNoTracking()
            .Where(x =>
                x.Activa &&
                x.VigenteDesde <= hoy &&
                (
                    x.VigenteHasta == null ||
                    x.VigenteHasta >= hoy
                ));

        if (!string.IsNullOrWhiteSpace(categoria))
        {
            query = query.Where(
                x => x.Categoria == categoria);
        }

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var termino = $"%{texto}%";

            query = query.Where(x =>
                EF.Functions.ILike(
                    x.IdPolitica,
                    termino) ||
                EF.Functions.ILike(
                    x.Seccion,
                    termino) ||
                EF.Functions.ILike(
                    x.Categoria,
                    termino) ||
                EF.Functions.ILike(
                    x.Texto,
                    termino));
        }

        return await query
            .OrderBy(x => x.IdPolitica)
            .ToListAsync(cancellationToken);
    }
}