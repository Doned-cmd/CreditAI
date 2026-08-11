using CreditAI.Application.Indicadores;
using CreditAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreditAI.Infrastructure.Persistence.Repositories;

public class IndicadorRepository : IIndicadorRepository
{
    private readonly CreditDbContext _context;

    public IndicadorRepository(CreditDbContext context)
    {
        _context = context;
    }

    public async Task GuardarAsync(
        IndicadoresSolicitud indicadores,
        CancellationToken cancellationToken = default)
    {
        var existente = await _context.IndicadoresSolicitudes
            .FirstOrDefaultAsync(
                x => x.IdSolicitud == indicadores.IdSolicitud,
                cancellationToken);

        if (existente is null)
        {
            await _context.IndicadoresSolicitudes.AddAsync(
                indicadores,
                cancellationToken);
        }
        else
        {
            existente.RazonEndeudamiento =
                indicadores.RazonEndeudamiento;

            existente.MargenNeto =
                indicadores.MargenNeto;

            existente.CoberturaServicioDeuda =
                indicadores.CoberturaServicioDeuda;

            existente.RelacionMontoVentas =
                indicadores.RelacionMontoVentas;

            existente.AntiguedadMeses =
                indicadores.AntiguedadMeses;

            existente.CuotaMensualEstimada =
                indicadores.CuotaMensualEstimada;

            existente.CuotaAnualEstimada =
                indicadores.CuotaAnualEstimada;

            existente.DatosCompletos =
                indicadores.DatosCompletos;

            existente.Inconsistencias =
                indicadores.Inconsistencias;

            existente.CalculadoEn =
                indicadores.CalculadoEn;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IndicadoresSolicitud?> ObtenerPorSolicitudAsync(
        Guid idSolicitud,
        CancellationToken cancellationToken = default)
    {
        return await _context.IndicadoresSolicitudes
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.IdSolicitud == idSolicitud,
                cancellationToken);
    }
}