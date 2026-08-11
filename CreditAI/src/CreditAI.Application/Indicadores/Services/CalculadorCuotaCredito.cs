using CreditAI.Application.Indicadores.Interfaces;
using CreditAI.Domain.Entities;

namespace CreditAI.Application.Indicadores.Services;

public class CalculadorCuotaCredito : ICalculadorCuotaCredito
{
    public decimal? CalcularCuotaMensual(Solicitud solicitud)
    {
        if (solicitud.MontoSolicitado <= 0m ||
            solicitud.PlazoMeses <= 0)
        {
            return null;
        }

        /*
         * El dataset no proporciona una tasa de interés.
         *
         * Para el prototipo se utiliza una estimación simple
         * del servicio de capital:
         *
         * monto / plazo
         *
         * Esta estrategia debe documentarse en README.
         */
        return decimal.Round(
            solicitud.MontoSolicitado /
            solicitud.PlazoMeses,
            2);
    }
}