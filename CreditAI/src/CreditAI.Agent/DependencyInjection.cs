using CreditAI.Agent.Agents;
using CreditAI.Agent.Configuration;
using CreditAI.Agent.Observability;
using CreditAI.Agent.Services;
using CreditAI.Agent.Tools;
using CreditAI.Agent.Validation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CreditAI.Agent;

public static class DependencyInjection
{
    public static IServiceCollection AddAgent(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<OpenRouterOptions>(
            configuration.GetSection(
                OpenRouterOptions.SectionName));
        //Pool OpenRouter
        services.AddScoped<OpenRouterChatClientFactory>();

        //Tools
        services.AddScoped<ObtenerSolicitudTool>();
        services.AddScoped<CalcularIndicadoresTool>();
        services.AddScoped<BuscarPoliticaTool>();
        services.AddScoped<RegistrarDictamenTool>();
        services.AddScoped<MetricasCarteraTool>();

        //Agent
        services.AddScoped<CreditAnalysisAgent>();
        services.AddScoped<PortfolioMetricsAgent>();
        
        //Validadores
        services.AddScoped<DictamenGuardrailValidator>();

        //Observabilidad
        services.AddScoped<AgentRunTracker>();
        services.AddScoped<AgentExecutionContext>();
        services.AddScoped<AgentRunTracker>();

        services.AddScoped<
            IModelCostCalculator,
            ModelCostCalculator>();
        
        return services;
    }
}