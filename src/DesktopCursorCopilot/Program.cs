using System;

using System.Collections.Generic;

using System.IO;

using System.Windows.Forms;

using DesktopCursorCopilot.Services;

using DesktopCursorCopilot.UI;

using DesktopCursorCopilot.Domain;

using DotNetEnv;



namespace DesktopCursorCopilot;



internal static class Program

{

    [STAThread]

    private static void Main()

    {

        Application.EnableVisualStyles();

        Application.SetCompatibleTextRenderingDefault(false);



        // Load .env file if it exists (check multiple locations)

        var envPaths = new List<string>();

        

        // Check current working directory first (most common when running from IDE)

        var currentDir = Directory.GetCurrentDirectory();

        envPaths.Add(Path.Combine(currentDir, ".env"));

        // Also check project subdirectory if we're in solution root

        envPaths.Add(Path.Combine(currentDir, "src", "DesktopCursorCopilot", ".env"));

        

        // Check executable directory

        var exeDir = Path.GetDirectoryName(Application.ExecutablePath);

        if (!string.IsNullOrEmpty(exeDir))

        {

            envPaths.Add(Path.Combine(exeDir, ".env"));

        }

        

        // Check base directory (for development)

        envPaths.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env"));

        

        // Check project source directory (for development from source)

        var assemblyDir = Path.GetDirectoryName(typeof(Program).Assembly.Location);

        if (!string.IsNullOrEmpty(assemblyDir))

        {

            envPaths.Add(Path.Combine(assemblyDir, ".env"));

            

            // Try going up directories from bin/Debug/net8.0-windows -> project root

            var dir = Directory.GetParent(assemblyDir);

            for (int i = 0; i < 4 && dir != null; i++)

            {

                envPaths.Add(Path.Combine(dir.FullName, ".env"));

                dir = dir.Parent;

            }

        }

        

        // Load the first .env file found

        string? loadedPath = null;

        foreach (var envPath in envPaths)

        {

            if (File.Exists(envPath))

            {

                Env.Load(envPath);

                loadedPath = envPath;

                break;

            }

        }



        var settingsService = new SettingsService();

        AppConfig.Initialize(settingsService);



        // Initialize logging service with settings

        var settings = settingsService.GetSettings();

        var loggingService = new LoggingService();

        loggingService.Configure(settings.LoggingEnabled, settings.LogLevel);

        loggingService.LogInfo("Application started");



        // Check if API key is set for the selected provider

        bool apiKeySet = settings.AIProvider switch

        {

            Domain.AIProvider.OpenAI => !string.IsNullOrWhiteSpace(settings.OpenAIApiKey) || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OPENAI_API_KEY")),

            Domain.AIProvider.Anthropic => !string.IsNullOrWhiteSpace(settings.AnthropicApiKey),

            _ => false

        };

        if (!apiKeySet)

        {

            var providerName = settings.AIProvider == Domain.AIProvider.OpenAI ? "OpenAI" : "Anthropic";

            loggingService.LogError($"{providerName} API key is not set");

            MessageBox.Show(

                $"{providerName} API key is not set. Configure it in Settings.",

                "Configuration error",

                MessageBoxButtons.OK,

                MessageBoxIcon.Error

            );

            return;

        }



        var hotkeyService = new HotkeyService();

        var windowCaptureService = new WindowCaptureService();

        var screenshotService = new ScreenshotService(windowCaptureService);

        var promptGenerator = new CursorPromptGenerator();

        var appFilterService = new ApplicationFilterService(windowCaptureService, settingsService);

        var cursorDetectionService = new CursorDetectionService();

        var cursorTypingService = new CursorTypingService(cursorDetectionService);

        var ocrService = new OCRService();

        // User story services
        var userStoryParser = new UserStoryParser();
        var userStoryPasteService = new UserStoryPasteService(cursorDetectionService, loggingService);
        var userStoryProcessor = new UserStoryProcessor(userStoryParser, userStoryPasteService, loggingService);



        var trayContext = new TrayAppContext(

            hotkeyService,

            screenshotService,

            promptGenerator,

            settingsService,

            appFilterService,

            windowCaptureService,

            cursorDetectionService,

            cursorTypingService,

            ocrService,

            loggingService,

            userStoryProcessor

        );



        Application.Run(trayContext);

    }

}

