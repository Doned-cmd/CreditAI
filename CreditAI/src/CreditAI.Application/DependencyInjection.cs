using CreditAI.Application.Indicadores.Interfaces;
using CreditAI.Application.Indicadores.Services;
using CreditAI.Application.Dictamenes.Interfaces;
using CreditAI.Application.Dictamenes.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CreditAI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<
            IIndicadoresService,
            IndicadoresService>();

        services.AddScoped<
            ICalculadorCuotaCredito,
            CalculadorCuotaCredito>();
            
        services.AddScoped<
            IProcesarIndicadoresService,
            ProcesarIndicadoresService>();

        services.AddScoped<
            IAutorizarDictamenService,
            AutorizarDictamenService>();
        return services;
    }
}