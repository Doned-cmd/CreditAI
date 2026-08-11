using System.Text.Json;
using CreditAI.Application.Indicadores.Interfaces;
using CreditAI.Application.Interfaces;
using CreditAI.Domain.Entities;

namespace CreditAI.Application.Indicadores.Services;

public class ProcesarIndicadoresService
    : IProcesarIndicadoresService
{
    private readonly ISolicitudRepository _solicitudRepository;
    private readonly IIndicadorRepository _indicadorRepository;
    private readonly IIndicadoresService _indicadoresService;

    public ProcesarIndicadoresService(
        ISolicitudRepository solicitudRepository,
        IIndicadorRepository indicadorRepository,
        IIndicadoresService indicadoresService)
    {
        _solicitudRepository = solicitudRepository;
        _indicadorRepository = indicadorRepository;
        _indicadoresService = indicadoresService;
    }

    public async Task<IndicadoresSolicitud> ProcesarAsync(
        Guid idSolicitud,
        CancellationToken cancellationToken = default)
    {
        var solicitud =
            await _solicitudRepository.ObtenerPorIdAsync(
                idSolicitud,
                cancellationToken);

        if (solicitud is null)
        {
            throw new InvalidOperationException(
                $"No existe la solicitud {idSolicitud}.");
        }

        var resultado =
            _indicadoresService.Calcular(solicitud);

        var indicadores = new IndicadoresSolicitud
        {
            IdSolicitud = solicitud.IdSolicitud,

            RazonEndeudamiento =
                resultado.RazonEndeudamiento,

            MargenNeto =
                resultado.MargenNeto,

            CoberturaServicioDeuda =
                resultado.CoberturaServicioDeuda,

            RelacionMontoVentas =
                resultado.RelacionMontoVentas,

            AntiguedadMeses =
                resultado.AntiguedadMeses,

            CuotaMensualEstimada =
                resultado.CuotaMensualEstimada,

            CuotaAnualEstimada =
                resultado.CuotaAnualEstimada,

            DatosCompletos =
                resultado.DatosCompletos,

            Inconsistencias =
                JsonDocument.Parse(
                    JsonSerializer.Serialize(
                        resultado.Inconsistencias)),

            CalculadoEn =
                DateTimeOffset.UtcNow
        };

        await _indicadorRepository.GuardarAsync(
            indicadores,
            cancellationToken);

        return indicadores;
    }
}