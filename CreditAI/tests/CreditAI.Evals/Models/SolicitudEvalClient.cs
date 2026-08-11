using System.Net;
using System.Net.Http.Json;
using CreditAI.Evals.Models;

namespace CreditAI.Evals.Services;

public class SolicitudEvalClient
{
    private readonly HttpClient _httpClient;

    public SolicitudEvalClient(
        HttpClient httpClient)
    {
        _httpClient =
            httpClient;
    }

    public async Task<List<SolicitudEval>> ObtenerTodasAsync(
        CancellationToken cancellationToken = default)
    {
        var solicitudes =
            new List<SolicitudEval>();

        var page = 1;

        while (true)
        {
            var response =
                await _httpClient
                    .GetFromJsonAsync<SolicitudesEvalResponse>(
                        $"/api/solicitudes?page={page}&pageSize=100",
                        cancellationToken);

            if (response is null)
            {
                throw new InvalidOperationException(
                    "La API no devolvió solicitudes.");
            }

            solicitudes.AddRange(
                response.Items);

            if (!response.Pagination.HasNextPage)
            {
                break;
            }

            page++;
        }

        return solicitudes;
    }

    public async Task<IndicadoresEval?> ObtenerIndicadoresAsync(
        Guid idSolicitud,
        CancellationToken cancellationToken = default)
    {
        var response =
            await _httpClient.GetAsync(
                $"/api/solicitudes/{idSolicitud}/indicadores",
                cancellationToken);

        if (response.StatusCode ==
            HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<IndicadoresEval>(
                cancellationToken:
                    cancellationToken);
    }

    public async Task<IndicadoresEval> CalcularIndicadoresAsync(
        Guid idSolicitud,
        CancellationToken cancellationToken = default)
    {
        var response =
            await _httpClient.PostAsync(
                $"/api/solicitudes/{idSolicitud}/calcular-indicadores",
                null,
                cancellationToken);

        response.EnsureSuccessStatusCode();

        var indicadores =
            await response.Content
                .ReadFromJsonAsync<IndicadoresEval>(
                    cancellationToken:
                        cancellationToken);

        return indicadores
            ?? throw new InvalidOperationException(
                "No se devolvieron indicadores.");
    }

    public async Task<IndicadoresEval> ObtenerOCrearIndicadoresAsync(
        Guid idSolicitud,
        CancellationToken cancellationToken = default)
    {
        var existentes =
            await ObtenerIndicadoresAsync(
                idSolicitud,
                cancellationToken);

        if (existentes is not null)
        {
            return existentes;
        }

        return await CalcularIndicadoresAsync(
            idSolicitud,
            cancellationToken);
    }
}