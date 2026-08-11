using CreditAI.Application.Indicadores;
using CreditAI.Infrastructure.Persistence;
using CreditAI.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CreditAI.Domain.Enums;
using Npgsql;
using CreditAI.Application.Interfaces;
namespace CreditAI.Infrastructure;

public static class DependencyInjection
{
   public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("PostgreSQL")
            ?? throw new InvalidOperationException(
                "No se encontró la cadena de conexión PostgreSQL.");

        var dataSourceBuilder =
            new NpgsqlDataSourceBuilder(connectionString);

        dataSourceBuilder.MapEnum<DecisionDictamen>(
            "decision_dictamen",
            new UpperSnakeCaseNameTranslator());

        dataSourceBuilder.MapEnum<NivelRiesgo>(
            "nivel_riesgo",
            new UpperSnakeCaseNameTranslator());

        dataSourceBuilder.MapEnum<EstadoDictamen>(
            "estado_dictamen",
            new UpperSnakeCaseNameTranslator());

        dataSourceBuilder.MapEnum<SectorEmpresa>(
            "sector_empresa",
            new UpperSnakeCaseNameTranslator());

        dataSourceBuilder.MapEnum<TipoGarantia>(
            "tipo_garantia",
            new UpperSnakeCaseNameTranslator());

        dataSourceBuilder.MapEnum<TipoPolitica>(
            "tipo_politica",
            new UpperSnakeCaseNameTranslator());

        dataSourceBuilder.MapEnum<EstadoAgentRun>(
            "estado_agent_run",
            new UpperSnakeCaseNameTranslator());

        var dataSource =
            dataSourceBuilder.Build();

        services.AddDbContext<CreditDbContext>(
            options =>
                options.UseNpgsql(dataSource));

        services.AddScoped<
            ISolicitudRepository,
            SolicitudRepository>();

        services.AddScoped<
            IIndicadorRepository,
            IndicadorRepository>();

        services.AddScoped<
            IPoliticaRepository,
            PoliticaRepository>();

        services.AddScoped<
            IDictamenRepository,
            DictamenRepository>();

        services.AddScoped<
            IMetricasCarteraRepository,
            MetricasCarteraRepository>();

        services.AddScoped<
            IAgentRunRepository,
            AgentRunRepository>();

        return services;
    }
}