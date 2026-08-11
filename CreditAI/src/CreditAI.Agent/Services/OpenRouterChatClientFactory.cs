using Azure;
using CreditAI.Agent.Configuration;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;

namespace CreditAI.Agent.Services;

public class OpenRouterChatClientFactory
{
    private readonly OpenRouterOptions _options;

    public OpenRouterChatClientFactory(
        IOptions<OpenRouterOptions> options)
    {
        _options = options.Value;
    }

    public IChatClient Create()
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException(
                "No se configuró OpenRouter:ApiKey.");
        }

        if (string.IsNullOrWhiteSpace(_options.Model))
        {
            throw new InvalidOperationException(
                "No se configuró OpenRouter:Model.");
        }

        var openAiClient = new OpenAIClient(
            new AzureKeyCredential(_options.ApiKey),
            new OpenAIClientOptions
            {
                Endpoint = new Uri(_options.BaseUrl)
            });

        ChatClient chatClient =
            openAiClient.GetChatClient(_options.Model);

        return chatClient.AsIChatClient();
    }
}