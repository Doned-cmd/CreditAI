namespace CreditAI.Domain.Entities;

public class DictamenPolitica
{
    public Guid Id { get; set; }

    public Guid IdDictamen { get; set; }

    public string IdPolitica { get; set; } = string.Empty;

    public string Seccion { get; set; } = string.Empty;

    public string TextoLiteral { get; set; } = string.Empty;

    public DateTimeOffset CreadoEn { get; set; }

    public Dictamen Dictamen { get; set; } = null!;

    public Politica Politica { get; set; } = null!;
    public string Resultado { get; set; } = string.Empty;

    public string Justificacion { get; set; } = string.Empty;
}
