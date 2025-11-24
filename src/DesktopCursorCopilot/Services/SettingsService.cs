using System;

using System.IO;

using System.Linq;

using System.Text.Json;

using DesktopCursorCopilot.Domain;



namespace DesktopCursorCopilot.Services;



public class SettingsService

{

    private readonly string _settingsPath;

    private AppSettings? _settings;



    public SettingsService()

    {

        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        var appFolder = Path.Combine(appDataPath, "DesktopCursorCopilot");

        Directory.CreateDirectory(appFolder);

        _settingsPath = Path.Combine(appFolder, "settings.json");

    }



    public AppSettings LoadSettings()

    {

        if (_settings != null)

        {

            return _settings;

        }



        if (!File.Exists(_settingsPath))

        {

            _settings = new AppSettings();

            SaveSettings(_settings);

            return _settings;

        }



        try

        {

            var json = File.ReadAllText(_settingsPath);

            _settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();

        }

        catch

        {

            _settings = new AppSettings();

        }



        // Environment variable override for API key

        var envApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

        if (!string.IsNullOrWhiteSpace(envApiKey))

        {

            _settings.OpenAIApiKey = envApiKey;

        }



        return _settings;

    }



    public void SaveSettings(AppSettings settings)

    {

        _settings = settings ?? throw new ArgumentNullException(nameof(settings));



        try

        {

            var options = new JsonSerializerOptions { WriteIndented = true };

            var json = JsonSerializer.Serialize(settings, options);

            File.WriteAllText(_settingsPath, json);

        }

        catch (Exception ex)

        {

            throw new InvalidOperationException($"Failed to save settings: {ex.Message}", ex);

        }

    }



    public AppSettings GetSettings()

    {

        return LoadSettings();

    }

    public void AddPromptToHistory(string prompt)

    {

        if (string.IsNullOrWhiteSpace(prompt))

        {

            return;

        }

        var settings = GetSettings();

        // Remove if already exists (to move to top)

        settings.PromptHistory.Remove(prompt);

        // Add to beginning

        settings.PromptHistory.Insert(0, prompt);

        // Trim to max size

        if (settings.PromptHistory.Count > settings.MaxPromptHistorySize)

        {

            settings.PromptHistory = settings.PromptHistory.Take(settings.MaxPromptHistorySize).ToList();

        }

        SaveSettings(settings);

    }

    public void ClearPromptHistory()

    {

        var settings = GetSettings();

        settings.PromptHistory.Clear();

        SaveSettings(settings);

    }

}

