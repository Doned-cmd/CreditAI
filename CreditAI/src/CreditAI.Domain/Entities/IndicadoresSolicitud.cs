using System.Text.Json;

namespace CreditAI.Domain.Entities;

public class IndicadoresSolicitud
{
    public Guid IdSolicitud { get; set; }

    public decimal? RazonEndeudamiento { get; set; }

    public decimal? MargenNeto { get; set; }

    public decimal? CoberturaServicioDeuda { get; set; }

    public decimal? RelacionMontoVentas { get; set; }

    public int AntiguedadMeses { get; set; }

    public decimal? CuotaMensualEstimada { get; set; }

    public decimal? CuotaAnualEstimada { get; set; }

    public bool DatosCompletos { get; set; }

    public JsonDocument Inconsistencias { get; set; } =
        JsonDocument.Parse("[]");

    public DateTimeOffset CalculadoEn { get; set; }

    public Solicitud Solicitud { get; set; } = null!;
}