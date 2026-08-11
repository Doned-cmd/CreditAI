using CreditAI.Agent.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;

namespace CreditAI.Api.Controllers;

[ApiController]
[Route("api/ai-test")]
public class AiTestController : ControllerBase
{
    private readonly OpenRouterChatClientFactory _factory;

    public AiTestController(
        OpenRouterChatClientFactory factory)
    {
        _factory = factory;
    }

    [HttpGet]
    public async Task<IActionResult> Test(
        CancellationToken cancellationToken)
    {
        var client = _factory.Create();

        var options = new ChatOptions
        {
            MaxOutputTokens = 100
        };

        var response = await client.GetResponseAsync(
            "Responde únicamente: conexión correcta",
            options,
            cancellationToken);

        return Ok(new
        {
            respuesta = response.Text
        });
    }
}