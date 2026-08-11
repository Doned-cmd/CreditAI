using System.Net.Http.Headers;
using System.Text.Json;
using CreditAI.Evals.Models;

namespace CreditAI.Evals.Services;

public class AgentEvalClient
{
    private readonly HttpClient _httpClient;

    private readonly JsonSerializerOptions _jsonOptions =
        new()
        {
            PropertyNameCaseInsensitive = true
        };

    public AgentEvalClient(
        HttpClient httpClient)
    {
        _httpClient =
            httpClient;
    }

    public async Task<AgentEvaluationResponse> EjecutarAsync(
        Guid idSolicitud,
        CancellationToken cancellationToken = default)
    {
        var resultado =
            new AgentEvaluationResponse();

        using var request =
            new HttpRequestMessage(
                HttpMethod.Post,
                $"/api/agent/analizar-stream/{idSolicitud}");

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue(
                "text/event-stream"));

        request.Headers.Add(
            "Idempotency-Key",
            Guid.NewGuid().ToString());

        using var response =
            await _httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var stream =
            await response.Content
                .ReadAsStreamAsync(
                    cancellationToken);

        using var reader =
            new StreamReader(
                stream);

        string? eventName =
            null;

        while (!reader.EndOfStream)
        {
            var line =
                await reader.ReadLineAsync(
                    cancellationToken);

            if (line is null)
            {
                break;
            }

            if (line.StartsWith(
                "event:",
                StringComparison.OrdinalIgnoreCase))
            {
                eventName =
                    line["event:".Length..]
                        .Trim();

                continue;
            }

            if (!line.StartsWith(
                "data:",
                StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var json =
                line["data:".Length..]
                    .Trim();

            ProcesarEvento(
                eventName,
                json,
                resultado);

            if (
                eventName == "completado" ||
                eventName == "error")
            {
                break;
            }
        }

        return resultado;
    }

    private void ProcesarEvento(
        string? eventName,
        string json,
        AgentEvaluationResponse resultado)
    {
        if (string.IsNullOrWhiteSpace(
            eventName))
        {
            return;
        }

        using var document =
            JsonDocument.Parse(
                json);

        var root =
            document.RootElement;

        switch (eventName)
        {
            case "iniciado":

                if (
                    root.TryGetProperty(
                        "idRun",
                        out var iniciadoRun))
                {
                    resultado.IdRun =
                        iniciadoRun.GetGuid();
                }

                break;

            case "guardrails":

                resultado.Guardrails =
                    root.Clone();

                break;

            case "completado":

                if (
                    root.TryGetProperty(
                        "idRun",
                        out var completadoRun))
                {
                    resultado.IdRun =
                        completadoRun.GetGuid();
                }

                if (
                    root.TryGetProperty(
                        "dictamen",
                        out var dictamen))
                {
                    resultado.Dictamen =
                        dictamen.Deserialize<EvalDictamen>(
                            _jsonOptions);
                }

                break;

            case "error":

                resultado.Error =
                    root.TryGetProperty(
                        "mensaje",
                        out var mensaje)
                        ? mensaje.GetString()
                        : json;

                break;
        }
    }
}