using System.Text.Json;
using CreditAI.Domain.Enums;

namespace CreditAI.Domain.Entities;

public class Dictamen
{
    public Guid IdDictamen { get; set; }

    public Guid IdSolicitud { get; set; }

    public DecisionDictamen Decision { get; set; }

    public decimal? MontoRecomendado { get; set; }

    public int? PlazoRecomendadoMeses { get; set; }

    public NivelRiesgo NivelRiesgo { get; set; }

    public bool RequiereAutorizacionHumana { get; set; }

    public EstadoDictamen Estado { get; set; }

    public decimal? Confianza { get; set; }

    public JsonDocument Motivos { get; set; } =
        JsonDocument.Parse("[]");

    // Snapshot de los indicadores utilizados por el LLM
    public decimal? RazonEndeudamiento { get; set; }

    public decimal? MargenNeto { get; set; }

    public decimal? CoberturaServicioDeuda { get; set; }

    public decimal? RelacionMontoVentas { get; set; }

    public int AntiguedadMeses { get; set; }

    // Tope efectivo utilizado para G3
    public decimal? MontoMaximoPolitica { get; set; }

    public Guid ClaveIdempotencia { get; set; }

    public DateTimeOffset CreadoEn { get; set; }

    public DateTimeOffset ActualizadoEn { get; set; }

    public Solicitud Solicitud { get; set; } = null!;

    public ICollection<DictamenPolitica> Politicas { get; set; } = [];
}