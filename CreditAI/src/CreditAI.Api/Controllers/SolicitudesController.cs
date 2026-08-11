using CreditAI.Application.Interfaces;
using CreditAI.Application.Indicadores;
using Microsoft.AspNetCore.Mvc;
using CreditAI.Application.Indicadores.Interfaces;

namespace CreditAI.Api.Controllers;

[ApiController]
[Route("api/solicitudes")]
public class SolicitudesController : ControllerBase
{
    private readonly ISolicitudRepository _solicitudRepository;
    private readonly IProcesarIndicadoresService _procesarIndicadoresService;
    private readonly IIndicadorRepository _indicadorRepository;

    public SolicitudesController(
        ISolicitudRepository solicitudRepository,
        IProcesarIndicadoresService procesarIndicadoresService,
        IIndicadorRepository indicadorRepository)
    {
        _solicitudRepository =
            solicitudRepository;

        _procesarIndicadoresService =
            procesarIndicadoresService;

        _indicadorRepository =
            indicadorRepository;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodas(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest(new
            {
                error =
                    "page debe ser mayor o igual a 1."
            });
        }

        if (pageSize < 1 ||
            pageSize > 100)
        {
            return BadRequest(new
            {
                error =
                    "pageSize debe estar entre 1 y 100."
            });
        }

        var resultado =
            await _solicitudRepository
                .ObtenerPaginadasAsync(
                    page,
                    pageSize,
                    search,
                    cancellationToken);

        return Ok(new
        {
            items =
                resultado.Items.Select(
                    x => new
                    {
                        x.IdSolicitud,
                        x.NombreEmpresa,

                        sector =
                            x.Sector.ToString(),

                        x.MesesOperacion,
                        x.MontoSolicitado,
                        x.PlazoMeses,
                        x.DestinoFondos,
                        x.VentasAnuales,
                        x.UtilidadNeta,
                        x.ActivosTotales,
                        x.PasivosTotales,
                        x.DeudaVigenteAnual,
                        x.ScoreHistorial,

                        garantiaOfrecida =
                            x.GarantiaOfrecida.ToString(),

                        x.FechaSolicitud
                    }),

            pagination = new
            {
                resultado.Page,
                resultado.PageSize,
                resultado.TotalItems,
                resultado.TotalPages,
                resultado.HasPreviousPage,
                resultado.HasNextPage
            }
        });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObtenerPorId(
        Guid id,
        CancellationToken cancellationToken)
    {
        var solicitud =
            await _solicitudRepository.ObtenerPorIdAsync(
                id,
                cancellationToken);

        if (solicitud is null)
        {
            return NotFound(new
            {
                error = "Solicitud no encontrada."
            });
        }

        return Ok(new
        {
            solicitud.IdSolicitud,
            solicitud.NombreEmpresa,

            sector =
                solicitud.Sector.ToString(),

            solicitud.MesesOperacion,
            solicitud.MontoSolicitado,
            solicitud.PlazoMeses,
            solicitud.DestinoFondos,
            solicitud.VentasAnuales,
            solicitud.UtilidadNeta,
            solicitud.ActivosTotales,
            solicitud.PasivosTotales,
            solicitud.DeudaVigenteAnual,
            solicitud.ScoreHistorial,

            garantiaOfrecida =
                solicitud.GarantiaOfrecida.ToString(),

            solicitud.FechaSolicitud
        });
    }

    [HttpPost("{id:guid}/calcular-indicadores")]
    public async Task<IActionResult> CalcularIndicadores(
        Guid id,
        CancellationToken cancellationToken)
    {
        var indicadores =
            await _procesarIndicadoresService.ProcesarAsync(
                id,
                cancellationToken);

        return Ok(indicadores);
    }

    [HttpGet("{idSolicitud:guid}/indicadores")]
    public async Task<IActionResult> ObtenerIndicadores(
            Guid idSolicitud,
            CancellationToken cancellationToken)
    {
        var indicadores =
            await _indicadorRepository
                .ObtenerPorSolicitudAsync(
                    idSolicitud,
                    cancellationToken);

        if (indicadores is null)
        {
            return NotFound();
        }

        return Ok(new
        {
            indicadores.IdSolicitud,
            indicadores.RazonEndeudamiento,
            indicadores.MargenNeto,
            indicadores.CoberturaServicioDeuda,
            indicadores.RelacionMontoVentas,
            indicadores.AntiguedadMeses,
            indicadores.CuotaMensualEstimada,
            indicadores.CuotaAnualEstimada,
            indicadores.DatosCompletos,
            indicadores.Inconsistencias,
            indicadores.CalculadoEn
        });
    }
}