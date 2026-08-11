using CreditAI.Domain.Entities;
using CreditAI.Domain.Models;

namespace CreditAI.Application.Indicadores.Interfaces;

public interface IIndicadoresService
{
    IndicadoresCalculados Calcular(Solicitud solicitud);
}