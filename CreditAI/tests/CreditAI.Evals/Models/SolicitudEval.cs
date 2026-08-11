namespace CreditAI.Evals.Models;

public class SolicitudEval
{
    public Guid IdSolicitud { get; set; }

    public string NombreEmpresa { get; set; } = string.Empty;

    public string Sector { get; set; } = string.Empty;

    public int MesesOperacion { get; set; }

    public decimal MontoSolicitado { get; set; }

    public int PlazoMeses { get; set; }

    public string DestinoFondos { get; set; } = string.Empty;

    public decimal? VentasAnuales { get; set; }

    public decimal? UtilidadNeta { get; set; }

    public decimal? ActivosTotales { get; set; }

    public decimal? PasivosTotales { get; set; }

    public decimal? DeudaVigenteAnual { get; set; }

    public int? ScoreHistorial { get; set; }

    public string GarantiaOfrecida { get; set; } = string.Empty;
}

public class SolicitudesEvalResponse
{
    public List<SolicitudEval> Items { get; set; } = [];

    public PaginationEval Pagination { get; set; } = new();
}

public class PaginationEval
{
    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalItems { get; set; }

    public int TotalPages { get; set; }

    public bool HasPreviousPage { get; set; }

    public bool HasNextPage { get; set; }
}