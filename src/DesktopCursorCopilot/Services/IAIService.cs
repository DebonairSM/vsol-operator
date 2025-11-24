using System.Threading.Tasks;

namespace DesktopCursorCopilot.Services;

public interface IAIService
{
    Task<string> GenerateCursorPromptAsync(
        byte[] pngBytes,
        string systemPrompt,
        string userPrompt);
}


