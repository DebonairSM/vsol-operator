using System;

using DesktopCursorCopilot.Services;



namespace DesktopCursorCopilot;



public static class AppConfig

{

    private static SettingsService? _settingsService;

    private static Domain.AppSettings? _settings;



    public static void Initialize(SettingsService settingsService)

    {

        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));

        _settings = _settingsService.GetSettings();

    }



    public static string OpenAIModel => _settings?.OpenAIModel ?? "gpt-4o-mini";



    public static string? OpenAIApiKey

    {

        get

        {

            // Environment variable override takes precedence

            var envKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

            if (!string.IsNullOrWhiteSpace(envKey))

            {

                return envKey;

            }

            return _settings?.OpenAIApiKey;

        }

    }



    public static Domain.AppSettings? Settings => _settings;

}

