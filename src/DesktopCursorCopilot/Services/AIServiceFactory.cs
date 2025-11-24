using DesktopCursorCopilot.Domain;

namespace DesktopCursorCopilot.Services;

public class AIServiceFactory
{
    public static IAIService CreateService(AppSettings settings)
    {
        return settings.AIProvider switch
        {
            AIProvider.OpenAI => new OpenAIService(
                settings.OpenAIApiKey ?? throw new InvalidOperationException("OpenAI API key is not set."),
                settings.OpenAIModel
            ),
            AIProvider.Anthropic => throw new NotImplementedException("Anthropic provider is not yet implemented."),
            _ => throw new ArgumentException($"Unknown AI provider: {settings.AIProvider}")
        };
    }
}


