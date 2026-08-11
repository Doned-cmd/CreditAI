using CreditAI.Application.Common;
using CreditAI.Application.Interfaces;
using CreditAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreditAI.Infrastructure.Persistence.Repositories;

public class SolicitudRepository : ISolicitudRepository
{
    private readonly CreditDbContext _context;

    public SolicitudRepository(
        CreditDbContext context)
    {
        _context = context;
    }

    public async Task<Solicitud?> ObtenerPorIdAsync(
        Guid idSolicitud,
        CancellationToken cancellationToken = default)
    {
        return await _context.Solicitudes
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.IdSolicitud == idSolicitud,
                cancellationToken);
    }

    public async Task<PagedResult<Solicitud>> ObtenerPaginadasAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query =
            _context.Solicitudes
                .AsNoTracking()
                .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var filtro =
                search.Trim();

            query =
                query.Where(x =>
                    EF.Functions.ILike(
                        x.NombreEmpresa,
                        $"%{filtro}%"));
        }

        var totalItems =
            await query.CountAsync(
                cancellationToken);

        var items =
            await query
                .OrderByDescending(
                    x => x.FechaSolicitud)
                .ThenBy(
                    x => x.IdSolicitud)
                .Skip(
                    (page - 1) *
                    pageSize)
                .Take(pageSize)
                .ToListAsync(
                    cancellationToken);

        return new PagedResult<Solicitud>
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