using CreditAI.Application.Dictamenes.Interfaces;
using CreditAI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CreditAI.Api.Controllers;

[ApiController]
[Route("api/dictamenes")]
public class DictamenesController : ControllerBase
{
    private readonly IDictamenRepository _repository;
    private readonly IAutorizarDictamenService _autorizarService;

    public DictamenesController(
        IDictamenRepository repository,
        IAutorizarDictamenService autorizarService)
    {
        _repository = repository;
        _autorizarService = autorizarService;
    }

    [HttpGet("{idDictamen:guid}")]
    public async Task<IActionResult> Obtener(
        Guid idDictamen,
        CancellationToken cancellationToken)
    {
        var dictamen =
            await _repository
                .ObtenerPorIdAsync(
                    idDictamen,
                    cancellationToken);

        if (dictamen is null)
        {
            return NotFound();
        }

        return Ok(new
        {
            dictamen.IdDictamen,
            dictamen.IdSolicitud,

            decision =
                dictamen.Decision.ToString(),

            estado =
                dictamen.Estado.ToString(),

            dictamen.MontoRecomendado,
            dictamen.PlazoRecomendadoMeses,

            nivelRiesgo =
                dictamen.NivelRiesgo.ToString(),

            dictamen.RequiereAutorizacionHumana,
            dictamen.Confianza,

            motivos =
                dictamen.Motivos,

            politicas =
                dictamen.Politicas
                    .Select(p => new
                    {
                        p.IdPolitica,
                        p.Seccion,
                        p.TextoLiteral,
                        p.Resultado,
                        p.Justificacion
                    })
                    .ToList()
        });
    }

    [HttpPost("{idDictamen:guid}/confirmar")]
    public async Task<IActionResult> Confirmar(
        Guid idDictamen,
        CancellationToken cancellationToken)
    {
        var dictamen =
            await _autorizarService.ConfirmarAsync(
                idDictamen,
                cancellationToken);

        return Ok(new
        {
            dictamen.IdDictamen,
            dictamen.IdSolicitud,

            decision =
                dictamen.Decision.ToString(),

            estado =
                dictamen.Estado.ToString(),

            dictamen.MontoRecomendado,
            dictamen.PlazoRecomendadoMeses,

            nivelRiesgo =
                dictamen.NivelRiesgo.ToString(),

            dictamen.RequiereAutorizacionHumana,
            dictamen.Confianza,

            motivos =
                dictamen.Motivos,

            politicas =
                dictamen.Politicas
                    .Select(p => new
                    {
                        p.IdPolitica,
                        p.Seccion,
                        p.TextoLiteral,
                        p.Resultado,
                        p.Justificacion
                    })
                    .ToList()
        });
    }

    [HttpPost("{idDictamen:guid}/rechazar")]
    public async Task<IActionResult> Rechazar(
        Guid idDictamen,
        CancellationToken cancellationToken)
    {
        var dictamen =
            await _autorizarService.RechazarAsync(
                idDictamen,
                cancellationToken);

        return Ok(new
        {
            dictamen.IdDictamen,
            dictamen.IdSolicitud,

            decision =
                dictamen.Decision.ToString(),

            estado =
                dictamen.Estado.ToString(),

            dictamen.MontoRecomendado,
            dictamen.PlazoRecomendadoMeses,

            nivelRiesgo =
                dictamen.NivelRiesgo.ToString(),

            dictamen.RequiereAutorizacionHumana,
            dictamen.Confianza,

            motivos =
                dictamen.Motivos,

            politicas =
                dictamen.Politicas
                    .Select(p => new
                    {
                        p.IdPolitica,
                        p.Seccion,
                        p.TextoLiteral,
                        p.Resultado,
                        p.Justificacion
                    })
                    .ToList()
        });
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerPaginados(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 20,
    CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            return BadRequest(
                "La página debe ser mayor a cero.");
        }

        if (pageSize < 1 ||
            pageSize > 100)
        {
            return BadRequest(
                "El tamaño de página debe estar entre 1 y 100.");
        }

        var resultado =
            await _repository
                .ObtenerPaginadosAsync(
                    page,
                    pageSize,
                    cancellationToken);

        return Ok(new
        {
            items =
                resultado.Items.Select(
                    x => new
                    {
                        x.IdDictamen,
                        x.IdSolicitud,

                        nombreEmpresa =
                            x.Solicitud
                                .NombreEmpresa,

                        decision =
                            x.Decision
                                .ToString(),

                        estado =
                            x.Estado
                                .ToString(),

                        nivelRiesgo =
                            x.NivelRiesgo
                                .ToString(),

                        x.MontoRecomendado,
                        x.PlazoRecomendadoMeses,
                        x.RequiereAutorizacionHumana,
                        x.Confianza,
                        x.CreadoEn
                    }),

            pagination = new
            {
                resultado.Page,
                resultado.PageSize,
                resultado.TotalItems,
                resultado.TotalPages,

                hasPreviousPage =
                    resultado.Page > 1,

                hasNextPage =
                    resultado.Page <
                    resultado.TotalPages
            }
        });
    }


}