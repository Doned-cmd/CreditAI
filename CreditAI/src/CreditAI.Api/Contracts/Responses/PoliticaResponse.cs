using CreditAI.Domain.Enums;

namespace CreditAI.Api.Contracts.Responses;

public sealed record PoliticaResponse(
    string IdPolitica,
    string Seccion,
    string Categoria,
    TipoPolitica Tipo,
    string Texto,
    string Severidad,
    string Version,
    DateOnly VigenteDesde,
    DateOnly? VigenteHasta,
    bool Activa,
    string? ModificaPoliticaId
);