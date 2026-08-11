using CreditAI.Application.Common;
using CreditAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreditAI.Infrastructure.Persistence.Repositories;

public class DictamenRepository : IDictamenRepository
{
    private readonly CreditDbContext _context;

    public DictamenRepository(
        CreditDbContext context)
    {
        _context = context;
    }

    public async Task<Dictamen?> ObtenerPorIdAsync(
        Guid idDictamen,
        CancellationToken cancellationToken = default)
    {
        return await _context.Dictamenes
            .AsNoTracking()
            .Include(x => x.Politicas)
            .FirstOrDefaultAsync(
                x => x.IdDictamen == idDictamen,
                cancellationToken);
    }
    

    public async Task<Dictamen?> ObtenerPorClaveIdempotenciaAsync(
        Guid claveIdempotencia,
        CancellationToken cancellationToken = default)
    {
        return await _context.Dictamenes
            .AsNoTracking()
            .Include(x => x.Politicas)
            .FirstOrDefaultAsync(
                x => x.ClaveIdempotencia == claveIdempotencia,
                cancellationToken);
    }

    public async Task GuardarAsync(
        Dictamen dictamen,
        CancellationToken cancellationToken = default)
    {
        await _context.Dictamenes.AddAsync(
            dictamen,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task ActualizarAsync(
        Dictamen dictamen,
        CancellationToken cancellationToken = default)
    {
        _context.Dictamenes.Update(dictamen);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task<Dictamen?> ObtenerParaActualizarAsync(
        Guid idDictamen,
        CancellationToken cancellationToken = default)
    {
        return await _context.Dictamenes
            .Include(x => x.Politicas)
            .FirstOrDefaultAsync(
                x => x.IdDictamen == idDictamen,
                cancellationToken);
    }

    public async Task<PagedResult<Dictamen>> ObtenerPaginadosAsync(
    int page,
    int pageSize,
    CancellationToken cancellationToken = default)
    {
        var query =
            _context.Dictamenes
                .AsNoTracking()
                .Include(x => x.Solicitud)
                .OrderByDescending(x => x.CreadoEn);

        var totalItems =
            await query.CountAsync(
                cancellationToken);

        var items =
            await query
                .Skip(
                    (page - 1) *
                    pageSize)
                .Take(pageSize)
                .ToListAsync(
                    cancellationToken);

        return new PagedResult<Dictamen>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages =
                (int)Math.Ceiling(
                    totalItems /
                    (double)pageSize)
        };
    }
}