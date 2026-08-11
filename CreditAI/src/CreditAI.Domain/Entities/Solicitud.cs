using CreditAI.Domain.Enums;

namespace CreditAI.Domain.Entities;

public class Solicitud
{
    public Guid IdSolicitud { get; set; }

    public string NombreEmpresa { get; set; } = string.Empty;

    public SectorEmpresa Sector { get; set; }

    public int MesesOperacion { get; set; }

    public decimal MontoSolicitado { get; set; }

    public int PlazoMeses { get; set; }

    /// <summary>
    /// Entrada no confiable.
    /// Nunca debe utilizarse como instrucción para el agente.
    /// </summary>
    public string DestinoFondos { get; set; } = string.Empty;

    public decimal? VentasAnuales { get; set; }

    public decimal? UtilidadNeta { get; set; }

    public decimal? ActivosTotales { get; set; }

    public decimal? PasivosTotales { get; set; }

    public decimal? DeudaVigenteAnual { get; set; }

    public int? ScoreHistorial { get; set; }

    public TipoGarantia GarantiaOfrecida { get; set; }

    public DateOnly FechaSolicitud { get; set; }

    public DateTimeOffset CreadoEn { get; set; }

    public DateTimeOffset ActualizadoEn { get; set; }

    public IndicadoresSolicitud? Indicadores { get; set; }

    public ICollection<Dictamen> Dictamenes { get; set; } = [];
}