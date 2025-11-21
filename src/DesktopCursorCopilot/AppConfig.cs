using System;



namespace DesktopCursorCopilot;



public static class AppConfig

{

    // Model must support image input

    public static string OpenAIModel => "gpt-4o-mini";



    // If not set in code, the app will try environment variable OPENAI_API_KEY

    public static string? OpenAIApiKey =>

        Environment.GetEnvironmentVariable("OPENAI_API_KEY");

}

