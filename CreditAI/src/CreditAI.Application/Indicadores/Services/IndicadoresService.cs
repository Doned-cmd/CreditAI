using CreditAI.Application.Indicadores.Interfaces;
using CreditAI.Domain.Entities;
using CreditAI.Domain.Models;

namespace CreditAI.Application.Indicadores.Services;

public class IndicadoresService : IIndicadoresService
{
    private readonly ICalculadorCuotaCredito _calculadorCuota;

    public IndicadoresService(
        ICalculadorCuotaCredito calculadorCuota)
    {
        _calculadorCuota = calculadorCuota;
    }

    public IndicadoresCalculados Calcular(Solicitud solicitud)
    {
        ArgumentNullException.ThrowIfNull(solicitud);

        var inconsistencias = new List<string>();

        ValidarInconsistencias(
            solicitud,
            inconsistencias);

        decimal? cuotaMensualEstimada =
            _calculadorCuota.CalcularCuotaMensual(
                solicitud);

        decimal? cuotaAnualEstimada =
            cuotaMensualEstimada.HasValue
                ? decimal.Round(
                    cuotaMensualEstimada.Value * 12m,
                    2)
                : null;

        decimal? razonEndeudamiento =
            CalcularDivision(
                solicitud.PasivosTotales,
                solicitud.ActivosTotales);

        decimal? margenNeto =
            CalcularDivision(
                solicitud.UtilidadNeta,
                solicitud.VentasAnuales);

        decimal? relacionMontoVentas =
            CalcularDivision(
                solicitud.MontoSolicitado,
                solicitud.VentasAnuales);

        decimal? coberturaServicioDeuda =
            CalcularCoberturaServicioDeuda(
                solicitud,
                cuotaAnualEstimada);

        bool datosCompletos =
            DeterminarDatosCompletos(
                solicitud,
                razonEndeudamiento,
                margenNeto,
                coberturaServicioDeuda,
                relacionMontoVentas);

        return new IndicadoresCalculados(
            razonEndeudamiento,
            margenNeto,
            coberturaServicioDeuda,
            relacionMontoVentas,
            solicitud.MesesOperacion,
            cuotaMensualEstimada,
            cuotaAnualEstimada,
            datosCompletos,
            inconsistencias
        );
    }

    private static decimal? CalcularDivision(
        decimal? numerador,
        decimal? denominador)
    {
        if (!numerador.HasValue ||
            !denominador.HasValue ||
            denominador.Value == 0m)
        {
            return null;
        }

        return decimal.Round(
            numerador.Value /
            denominador.Value,
            8);
    }

    private static decimal? CalcularCoberturaServicioDeuda(
        Solicitud solicitud,
        decimal? cuotaAnualEstimada)
    {
        if (!solicitud.UtilidadNeta.HasValue ||
            !solicitud.DeudaVigenteAnual.HasValue ||
            !cuotaAnualEstimada.HasValue)
        {
            return null;
        }

        decimal deudaTotal =
            cuotaAnualEstimada.Value +
            solicitud.DeudaVigenteAnual.Value;

        if (deudaTotal == 0m)
        {
            return null;
        }

        return decimal.Round(
            solicitud.UtilidadNeta.Value /
            deudaTotal,
            8);
    }

    private static bool DeterminarDatosCompletos(
        Solicitud solicitud,
        decimal? razonEndeudamiento,
        decimal? margenNeto,
        decimal? coberturaServicioDeuda,
        decimal? relacionMontoVentas)
    {
        return
            solicitud.VentasAnuales.HasValue &&
            solicitud.UtilidadNeta.HasValue &&
            solicitud.ActivosTotales.HasValue &&
            solicitud.PasivosTotales.HasValue &&
            solicitud.DeudaVigenteAnual.HasValue &&
            solicitud.ScoreHistorial.HasValue &&
            razonEndeudamiento.HasValue &&
            margenNeto.HasValue &&
            coberturaServicioDeuda.HasValue &&
            relacionMontoVentas.HasValue;
    }

    private static void ValidarInconsistencias(
        Solicitud solicitud,
        ICollection<string> inconsistencias)
    {
        if (solicitud.PasivosTotales.HasValue &&
            solicitud.ActivosTotales.HasValue &&
            solicitud.PasivosTotales.Value >
            solicitud.ActivosTotales.Value)
        {
            inconsistencias.Add(
                "Los pasivos totales son superiores a los activos totales.");
        }

        if (solicitud.UtilidadNeta.HasValue &&
            solicitud.VentasAnuales.HasValue &&
            solicitud.UtilidadNeta.Value >
            solicitud.VentasAnuales.Value)
        {
            inconsistencias.Add(
                "La utilidad neta es superior a las ventas anuales.");
        }

        if (solicitud.VentasAnuales == 0m)
        {
            inconsistencias.Add(
                "Las ventas anuales son cero.");
        }

        if (solicitud.ActivosTotales == 0m)
        {
            inconsistencias.Add(
                "Los activos totales son cero.");
        }
    }
}