using CreditAI.Domain.Entities;

namespace CreditAI.Application.Indicadores.Interfaces;

public interface ICalculadorCuotaCredito
{
    decimal? CalcularCuotaMensual(Solicitud solicitud);
}