using CreditAI.Api.Contracts.Responses;
using CreditAI.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CreditAI.Api.Controllers;

[ApiController]
[Route("api/politicas")]
public class PoliticasController : ControllerBase
{
    private readonly IPoliticaRepository _repository;

    public PoliticasController(
        IPoliticaRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Buscar(
        [FromQuery] string? texto,
        [FromQuery] string? categoria,
        CancellationToken cancellationToken)
    {
        var politicas = await _repository.BuscarAsync(
            texto,
            categoria,
            cancellationToken);

        return Ok(
            politicas.Select(Map));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(
        string id,
        CancellationToken cancellationToken)
    {
        var politica =
            await _repository.ObtenerPorIdAsync(
                id,
                cancellationToken);

        if (politica is null)
        {
            return NotFound();
        }

        return Ok(new
        {
            politica = Map(politica),

            excepciones = politica.Excepciones
                .Where(x => x.Activa)
                .Select(Map)
        });
    }

    private static PoliticaResponse Map(
        Politica politica)
    {
        return new PoliticaResponse(
            politica.IdPolitica,
            politica.Seccion,
            politica.Categoria,
            politica.Tipo,
            politica.Texto,
            politica.Severidad,
            politica.Version,
            politica.VigenteDesde,
            politica.VigenteHasta,
            politica.Activa,
            politica.ModificaPoliticaId
        );
    }
}