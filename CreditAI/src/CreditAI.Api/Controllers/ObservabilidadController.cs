using CreditAI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CreditAI.Api.Controllers;

[ApiController]
[Route("api/observabilidad")]
public class ObservabilidadController : ControllerBase
{
    private readonly IAgentRunRepository _repository;

    public ObservabilidadController(
        IAgentRunRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("runs/{idRun:guid}")]
    public async Task<IActionResult> ObtenerRun(
        Guid idRun,
        CancellationToken cancellationToken)
    {
        var run =
            await _repository.ObtenerPorIdAsync(
                idRun,
                cancellationToken);

        if (run is null)
        {
            return NotFound(new
            {
                error = "Agent run no encontrado."
            });
        }

        return Ok(new
        {
            run.IdRun,
            run.IdSolicitud,
            run.SessionId,
            run.PromptVersion,
            run.Modelo,
            run.Estado,
            run.TokensEntrada,
            run.TokensSalida,
            run.CostoEstimado,
            run.LatenciaMs,
            run.Error,
            run.IniciadoEn,
            run.FinalizadoEn,

            tools = run.ToolCalls
                .OrderBy(x => x.Secuencia)
                .Select(x => new
                {
                    x.Secuencia,
                    x.NombreTool,
                    x.Argumentos,
                    x.Resultado,
                    x.Exitoso,
                    x.Error,
                    x.LatenciaMs,
                    x.EjecutadoEn
                })
        });
    }
}