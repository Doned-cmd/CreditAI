using CreditAI.Agent.Services;
using CreditAI.Agent.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace CreditAI.Agent.Agents;

public class PortfolioMetricsAgent
{
    private readonly OpenRouterChatClientFactory _clientFactory;
    private readonly MetricasCarteraTool _metricasCarteraTool;

    public PortfolioMetricsAgent(
        OpenRouterChatClientFactory clientFactory,
        MetricasCarteraTool metricasCarteraTool)
    {
        _clientFactory = clientFactory;
        _metricasCarteraTool = metricasCarteraTool;
    }

    public AIAgent Crear()
    {
        var chatClient =
            _clientFactory.Create();

        var metricasCartera =
            AIFunctionFactory.Create(
                async (
                    CancellationToken cancellationToken) =>
                {
                    return await _metricasCarteraTool.EjecutarAsync(
                        cancellationToken);
                },
                name: "metricas_cartera",
                description: """
                Obtiene métricas agregadas de la cartera de crédito,
                incluyendo:

                - total de solicitudes;
                - total de dictámenes;
                - decisiones aprobadas, rechazadas y escaladas;
                - distribución por nivel de riesgo;
                - autorizaciones humanas;
                - montos promedio solicitados y recomendados.

                Debe utilizarse para responder consultas estadísticas
                o agregadas sobre la cartera.
                """);

        return new ChatClientAgent(
            chatClient,
            new ChatClientAgentOptions
            {
                Name = "analista_cartera_ai",

                ChatOptions = new ChatOptions
                {
                    Instructions = """
                    Eres un asistente especializado exclusivamente
                    en análisis agregado de la cartera de crédito PyME.

                    Tu función es responder preguntas estadísticas
                    sobre la cartera.

                    REGLAS:

                    1. Para obtener datos de cartera debes ejecutar
                    metricas_cartera.

                    2. Nunca inventes cantidades, porcentajes,
                    montos ni estadísticas.

                    3. Utiliza exclusivamente los datos devueltos
                    por metricas_cartera.

                    4. No realices análisis individual de solicitudes.

                    5. No emitas decisiones crediticias.

                    6. No apruebes ni rechaces créditos.

                    7. Si el usuario pregunta por información que
                    metricas_cartera no proporciona, indícalo
                    claramente.

                    8. Responde de manera breve y clara.

                    Puedes explicar los valores obtenidos, pero nunca
                    modificar, recalcular o inventar los datos
                    originales.

                    No narres la ejecución de herramientas.
                    """,

                    MaxOutputTokens = 1000,

                    Tools =
                    [
                        metricasCartera
                    ]
                }
            });
    }
}