using CreditAI.Agent.Tools;
using Microsoft.AspNetCore.Mvc;

namespace CreditAI.Api.Controllers;

[ApiController]
[Route("api/metricas")]
public class MetricasController : ControllerBase
{
    private readonly MetricasCarteraTool _metricasCarteraTool;

    public MetricasController(
        MetricasCarteraTool metricasCarteraTool)
    {
        _metricasCarteraTool = metricasCarteraTool;
    }

    [HttpGet("cartera")]
    public async Task<IActionResult> ObtenerMetricasCartera(
        CancellationToken cancellationToken)
    {
        var metricas =
            await _metricasCarteraTool.EjecutarAsync(
                cancellationToken);

        return Ok(metricas);
    }
}