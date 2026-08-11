using System.Text.Json;

namespace CreditAI.Api.Helpers;

public static class SseWriter
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public static async Task WriteAsync(
        HttpResponse response,
        string eventName,
        object data,
        CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(
            data,
            JsonOptions);

        await response.WriteAsync(
            $"event: {eventName}\n",
            cancellationToken);

        await response.WriteAsync(
            $"data: {json}\n\n",
            cancellationToken);

        await response.Body.FlushAsync(
            cancellationToken);
    }
}