using System.Text.Json;
using CreditAI.Domain.Enums;

namespace CreditAI.Domain.Entities;

public class Politica
{
    public string IdPolitica { get; set; } = string.Empty;

    public string Seccion { get; set; } = string.Empty;

    public string Categoria { get; set; } = string.Empty;

    public TipoPolitica Tipo { get; set; }

    public string Texto { get; set; } = string.Empty;

    public string Severidad { get; set; } = string.Empty;

    public string Version { get; set; } = string.Empty;

    public DateOnly VigenteDesde { get; set; }

    public DateOnly? VigenteHasta { get; set; }

    public bool Activa { get; set; }

    public string? ModificaPoliticaId { get; set; }

    public JsonDocument? Condiciones { get; set; }

    public JsonDocument? Efectos { get; set; }

    public DateTimeOffset CreadoEn { get; set; }

    public Politica? ModificaPolitica { get; set; }

    public ICollection<Politica> Excepciones { get; set; } = [];

    public ICollection<DictamenPolitica> Dictamenes { get; set; } = [];
}