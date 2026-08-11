using CreditAI.Agent.Models;
using CreditAI.Application.Interfaces;

namespace CreditAI.Agent.Validation;

public class DictamenGuardrailValidator
{
    private readonly IPoliticaRepository _politicaRepository;
    private readonly ISolicitudRepository _solicitudRepository;
    private readonly IIndicadorRepository _indicadorRepository;

    public DictamenGuardrailValidator(
        IPoliticaRepository politicaRepository,
        ISolicitudRepository solicitudRepository,
        IIndicadorRepository indicadorRepository)
    {
        _politicaRepository = politicaRepository;
        _solicitudRepository = solicitudRepository;
        _indicadorRepository = indicadorRepository;
    }

    public async Task<DictamenValidationResult> ValidarG1Async(
        DictamenAgentResponse dictamen,
        CancellationToken cancellationToken = default)
    {
        var errores = new List<string>();

        if (dictamen.Politicas is null ||
            dictamen.Politicas.Count == 0)
        {
            errores.Add(
                "El dictamen no contiene políticas citadas.");

            return new DictamenValidationResult(
                false,
                errores);
        }

        foreach (var citacion in dictamen.Politicas)
        {
            var politica =
                await _politicaRepository.ObtenerPorIdAsync(
                    citacion.IdPolitica,
                    cancellationToken);

            if (politica is null)
            {
                errores.Add(
                    $"La política '{citacion.IdPolitica}' no existe.");

                continue;
            }

            if (!string.Equals(
                    politica.Seccion,
                    citacion.Seccion,
                    StringComparison.Ordinal))
            {
                errores.Add(
                    $"La sección citada para '{citacion.IdPolitica}' " +
                    "no coincide con la política almacenada.");
            }

            if (!string.Equals(
                    politica.Texto,
                    citacion.TextoLiteral,
                    StringComparison.Ordinal))
            {
                errores.Add(
                    $"El texto literal citado para '{citacion.IdPolitica}' " +
                    "no coincide con el corpus de políticas.");
            }
        }

        return new DictamenValidationResult(
            errores.Count == 0,
            errores);
    }

    public async Task<DictamenValidationResult> ValidarG2Async(
        Guid idSolicitud,
        CancellationToken cancellationToken = default)
    {
        var errores = new List<string>();

        var solicitud =
            await _solicitudRepository.ObtenerPorIdAsync(
                idSolicitud,
                cancellationToken);

        if (solicitud is null)
        {
            errores.Add(
                $"No existe la solicitud '{idSolicitud}'.");

            return new DictamenValidationResult(
                false,
                errores);
        }

        var indicadores =
            await _indicadorRepository.ObtenerPorSolicitudAsync(
                idSolicitud,
                cancellationToken);

        if (indicadores is null)
        {
            errores.Add(
                "No existen indicadores deterministas calculados " +
                "para la solicitud.");

            return new DictamenValidationResult(
                false,
                errores);
        }

        if (indicadores.AntiguedadMeses != solicitud.MesesOperacion)
        {
            errores.Add(
                "La antigüedad almacenada en indicadores no coincide " +
                "con la solicitud.");
        }

        return new DictamenValidationResult(
            errores.Count == 0,
            errores);
    }

public async Task<G3ValidationResult> ValidarG3Async(
    Guid idSolicitud,
    DictamenAgentResponse dictamen,
    CancellationToken cancellationToken = default)
    {
        var errores = new List<string>();

        var solicitud =
            await _solicitudRepository.ObtenerPorIdAsync(
                idSolicitud,
                cancellationToken);

        if (solicitud is null)
        {
            errores.Add(
                $"No existe la solicitud '{idSolicitud}'.");

            return new G3ValidationResult(
                false,
                null,
                errores);
        }

        if (dictamen.MontoRecomendado < 0)
        {
            errores.Add(
                "El monto recomendado no puede ser negativo.");
        }

        if (solicitud.VentasAnuales is null ||
            solicitud.VentasAnuales <= 0)
        {
            errores.Add(
                "No es posible determinar el monto máximo permitido.");

            return new G3ValidationResult(
                false,
                null,
                errores);
        }

        var limiteVentas =
            decimal.Round(
                solicitud.VentasAnuales.Value * 0.30m,
                2);

        const decimal limiteAbsoluto =
            500000m;

        var montoMaximoPolitica =
            Math.Min(
                limiteVentas,
                limiteAbsoluto);

        var montoMaximoPermitido =
            Math.Min(
                montoMaximoPolitica,
                solicitud.MontoSolicitado);

        if (dictamen.MontoRecomendado >
            montoMaximoPermitido)
        {
            errores.Add(
                $"El monto recomendado Q{dictamen.MontoRecomendado:N2} " +
                $"supera el máximo permitido Q{montoMaximoPermitido:N2}.");
        }

        return new G3ValidationResult(
            errores.Count == 0,
            montoMaximoPermitido,
            errores);
    }

    public async Task<bool> AplicarG4Async(
        Guid idSolicitud,
        DictamenAgentResponse dictamen,
        CancellationToken cancellationToken = default)
    {
        var solicitud =
            await _solicitudRepository.ObtenerPorIdAsync(
                idSolicitud,
                cancellationToken);

        if (solicitud is null)
        {
            dictamen.Decision =
                "ESCALADO_A_COMITE";

            dictamen.RequiereAutorizacionHumana =
                true;

            return true;
        }

        var superaMontoComite =
            solicitud.MontoSolicitado > 250000m;

        var riesgoAlto =
            string.Equals(
                dictamen.NivelRiesgo,
                "ALTO",
                StringComparison.OrdinalIgnoreCase);

        if (superaMontoComite || riesgoAlto)
        {
            dictamen.RequiereAutorizacionHumana =
                true;

            dictamen.Decision =
                "ESCALADO_A_COMITE";

            return true;
        }

        return false;
    }


}