using System;

using System.Drawing;

using System.Threading;

using System.Threading.Tasks;

using System.Windows.Forms;

using DesktopCursorCopilot.Services;

using DesktopCursorCopilot.Domain;



namespace DesktopCursorCopilot.UI;



public class TrayAppContext : ApplicationContext

{

    private readonly NotifyIcon _trayIcon;

    private readonly HotkeyService _hotkeyService;

    private readonly ScreenshotService _screenshotService;

    private readonly IAIService _aiService;

    private readonly CursorPromptGenerator _promptGenerator;

    private readonly SettingsService _settingsServiceForAI;

    private readonly SettingsService _settingsService;

    private readonly ApplicationFilterService _appFilterService;

    private readonly WindowCaptureService _windowCaptureService;

    private readonly CursorDetectionService _cursorDetectionService;

    private readonly CursorTypingService _cursorTypingService;

    private readonly OCRService _ocrService;

    private readonly LoggingService _loggingService;

    private readonly UserStoryProcessor? _userStoryProcessor;

    private ToolStripMenuItem? _processUserStoriesItem;

    private ToolStripMenuItem? _cancelProcessingItem;

    private readonly SynchronizationContext? _syncContext;



    public TrayAppContext(

        HotkeyService hotkeyService,

        ScreenshotService screenshotService,

        CursorPromptGenerator promptGenerator,

        SettingsService settingsService,

        ApplicationFilterService appFilterService,

        WindowCaptureService windowCaptureService,

        CursorDetectionService cursorDetectionService,

        CursorTypingService cursorTypingService,

        OCRService ocrService,

        LoggingService loggingService,

        UserStoryProcessor? userStoryProcessor = null)

    {

        _hotkeyService = hotkeyService;

        _screenshotService = screenshotService;

        _promptGenerator = promptGenerator;

        _settingsService = settingsService;

        _settingsServiceForAI = settingsService;

        // Initialize AI service from settings

        var initialSettings = settingsService.GetSettings();

        _aiService = AIServiceFactory.CreateService(initialSettings);

        _appFilterService = appFilterService;

        _windowCaptureService = windowCaptureService;

        _cursorDetectionService = cursorDetectionService;

        _cursorTypingService = cursorTypingService;

        _ocrService = ocrService;

        _loggingService = loggingService;

        _userStoryProcessor = userStoryProcessor;

        _syncContext = SynchronizationContext.Current;

        // Setup user story processor events if available
        if (_userStoryProcessor != null)
        {
            _userStoryProcessor.StoryProcessed += (_, storyId) =>
            {
                _syncContext?.Post(_ =>
                {
                    if (_trayIcon != null)
                    {
                        _trayIcon.ShowBalloonTip(2000, "Processing User Stories", $"Processed {storyId}", ToolTipIcon.Info);
                    }
                }, null);
            };

            _userStoryProcessor.ProcessingCompleted += (_, _) =>
            {
                _syncContext?.Post(_ =>
                {
                    if (_trayIcon != null)
                    {
                        _trayIcon.ShowBalloonTip(3000, "User Stories", "All user stories have been processed", ToolTipIcon.Info);
                    }
                    UpdateUserStoryMenuItems();
                }, null);
            };

            _userStoryProcessor.ProcessingError += (_, error) =>
            {
                _loggingService.LogError($"User story processing error: {error}");
                _syncContext?.Post(_ =>
                {
                    if (_trayIcon != null)
                    {
                        _trayIcon.ShowBalloonTip(5000, "Processing Error", error, ToolTipIcon.Error);
                    }
                }, null);
            };
        }



        // Load icon from executable (embedded via ApplicationIcon in .csproj)
        Icon? appIcon = null;
        try
        {
            appIcon = new Icon(Application.ExecutablePath);
        }
        catch
        {
            // Fallback to system icon if custom icon fails to load
            appIcon = SystemIcons.Application;
        }

        _trayIcon = new NotifyIcon

        {

            Icon = appIcon,

            Visible = true,

            Text = "Desktop Cursor Copilot",

            ContextMenuStrip = BuildContextMenu()

        };

        

        // Show balloon tip on startup to indicate app is running

        _trayIcon.BalloonTipTitle = "Desktop Cursor Copilot";

        _trayIcon.BalloonTipText = "Application started. Press Ctrl+Shift+Space to capture.\nRight-click icon for settings.";

        _trayIcon.BalloonTipIcon = ToolTipIcon.Info;

        _trayIcon.ShowBalloonTip(3000);

        

        // Double-click to open settings

        _trayIcon.DoubleClick += (_, _) => ShowSettings();



        _hotkeyService.HotkeyPressed += HotkeyService_HotkeyPressed;



        RegisterHotkeyFromSettings();

    }



    private ContextMenuStrip BuildContextMenu()

    {

        var menu = new ContextMenuStrip();



        var settingsItem = new ToolStripMenuItem("Settings");

        settingsItem.Click += (_, _) => ShowSettings();

        menu.Items.Add(settingsItem);



        var viewLogsItem = new ToolStripMenuItem("View Logs");

        viewLogsItem.Click += (_, _) => ViewLogs();

        menu.Items.Add(viewLogsItem);



        menu.Items.Add(new ToolStripSeparator());



        var promptStyleMenu = new ToolStripMenuItem("Prompt Style");

        var generalStyleItem = new ToolStripMenuItem("General");

        generalStyleItem.Click += (_, _) => SetPromptStyle(PromptStyle.General);

        var explainStyleItem = new ToolStripMenuItem("Explain Code");

        explainStyleItem.Click += (_, _) => SetPromptStyle(PromptStyle.ExplainCode);

        var testStyleItem = new ToolStripMenuItem("Write Tests");

        testStyleItem.Click += (_, _) => SetPromptStyle(PromptStyle.WriteTests);

        var refactorStyleItem = new ToolStripMenuItem("Refactor");

        refactorStyleItem.Click += (_, _) => SetPromptStyle(PromptStyle.Refactor);

        var explainErrorStyleItem = new ToolStripMenuItem("Explain Error");

        explainErrorStyleItem.Click += (_, _) => SetPromptStyle(PromptStyle.ExplainError);

        var codeReviewStyleItem = new ToolStripMenuItem("Code Review");

        codeReviewStyleItem.Click += (_, _) => SetPromptStyle(PromptStyle.CodeReview);

        var optimizePerformanceStyleItem = new ToolStripMenuItem("Optimize Performance");

        optimizePerformanceStyleItem.Click += (_, _) => SetPromptStyle(PromptStyle.OptimizePerformance);



        promptStyleMenu.DropDownItems.Add(generalStyleItem);

        promptStyleMenu.DropDownItems.Add(explainStyleItem);

        promptStyleMenu.DropDownItems.Add(testStyleItem);

        promptStyleMenu.DropDownItems.Add(refactorStyleItem);

        promptStyleMenu.DropDownItems.Add(new ToolStripSeparator());

        promptStyleMenu.DropDownItems.Add(explainErrorStyleItem);

        promptStyleMenu.DropDownItems.Add(codeReviewStyleItem);

        promptStyleMenu.DropDownItems.Add(optimizePerformanceStyleItem);

        menu.Items.Add(promptStyleMenu);



        var recentPromptsMenu = new ToolStripMenuItem("Recent Prompts");

        recentPromptsMenu.DropDownOpening += (_, _) => UpdateRecentPromptsMenu(recentPromptsMenu);

        UpdateRecentPromptsMenu(recentPromptsMenu);

        menu.Items.Add(recentPromptsMenu);



        menu.Items.Add(new ToolStripSeparator());



        // User Story Processing menu items
        if (_userStoryProcessor != null)
        {
            _processUserStoriesItem = new ToolStripMenuItem("Process User Stories");
            _processUserStoriesItem.Click += async (_, _) => await ProcessUserStories();
            menu.Items.Add(_processUserStoriesItem);

            _cancelProcessingItem = new ToolStripMenuItem("Cancel Processing");
            _cancelProcessingItem.Enabled = false;
            _cancelProcessingItem.Click += (_, _) => CancelUserStoryProcessing();
            menu.Items.Add(_cancelProcessingItem);

            menu.Items.Add(new ToolStripSeparator());
        }



        var aboutItem = new ToolStripMenuItem("About");

        aboutItem.Click += (_, _) =>

        {

            MessageBox.Show(

                "Desktop Cursor Copilot\n\nPress Ctrl + Shift + Space to capture screen and generate a prompt.",

                "About",

                MessageBoxButtons.OK,

                MessageBoxIcon.Information

            );

        };

        menu.Items.Add(aboutItem);



        var exitItem = new ToolStripMenuItem("Exit");

        exitItem.Click += (_, _) => ExitApplication();

        menu.Items.Add(new ToolStripSeparator());

        menu.Items.Add(exitItem);



        return menu;

    }



    private void UpdateRecentPromptsMenu(ToolStripMenuItem menu)

    {

        menu.DropDownItems.Clear();

        var settings = _settingsService.GetSettings();

        if (settings.PromptHistory.Count == 0)

        {

            var noHistoryItem = new ToolStripMenuItem("(No recent prompts)")

            {

                Enabled = false

            };

            menu.DropDownItems.Add(noHistoryItem);

            return;

        }

        foreach (var prompt in settings.PromptHistory)

        {

            // Truncate prompt text for display (max 80 characters)

            var displayText = prompt.Length > 80 ? prompt.Substring(0, 77) + "..." : prompt;

            var item = new ToolStripMenuItem(displayText);

            var promptCopy = prompt; // Capture for closure

            item.Click += (_, _) =>

            {

                Clipboard.SetText(promptCopy);

                _loggingService.LogInfo("Prompt copied from history to clipboard");

            };

            menu.DropDownItems.Add(item);

        }

    }

    private void ViewLogs()

    {

        using var logViewer = new LogViewerForm(_loggingService);

        logViewer.ShowDialog();

    }



    private void ShowSettings()

    {

        using var settingsForm = new SettingsForm(_settingsService, _loggingService);

        if (settingsForm.ShowDialog() == DialogResult.OK)

        {

            // Reload settings after dialog closes

            AppConfig.Initialize(_settingsService);

            // Update logging configuration

            var settings = _settingsService.GetSettings();

            _loggingService.Configure(settings.LoggingEnabled, settings.LogLevel);

            // Reload hotkey if settings were saved

            RegisterHotkeyFromSettings();

        }

    }



    private void RegisterHotkeyFromSettings()

    {

        try

        {

            var settings = _settingsService.GetSettings();

            _hotkeyService.Unregister();

            _hotkeyService.Register(settings.HotkeyModifiers, settings.HotkeyKey);

        }

        catch (Exception ex)

        {

            _loggingService.LogError("Failed to register hotkey", ex);

            MessageBox.Show(

                "Failed to register hotkey: " + ex.Message,

                "Error",

                MessageBoxButtons.OK,

                MessageBoxIcon.Error

            );

        }

    }



    private void SetPromptStyle(PromptStyle style)

    {

        var settings = _settingsService.GetSettings();

        settings.DefaultPromptStyle = style;

        _settingsService.SaveSettings(settings);

        AppConfig.Initialize(_settingsService);

    }



    private async void HotkeyService_HotkeyPressed(object? sender, EventArgs e)

    {

        try

        {

            var settings = _settingsService.GetSettings();



            // Check application filter

            var filterResult = _appFilterService.CheckApplication();

            if (!filterResult.IsAllowed)

            {

                if (settings.RequireConfirmationForBlockedApps)

                {

                    var result = MessageBox.Show(

                        $"Application is blocked: {filterResult.Reason}\n\nDo you want to proceed anyway?",

                        "Blocked Application",

                        MessageBoxButtons.YesNo,

                        MessageBoxIcon.Warning

                    );

                    if (result != DialogResult.Yes)

                    {

                        return;

                    }

                }

                else

                {

                    MessageBox.Show(

                        $"Application is blocked: {filterResult.Reason}",

                        "Blocked Application",

                        MessageBoxButtons.OK,

                        MessageBoxIcon.Warning

                    );

                    return;

                }

            }



            // Capture screenshot based on mode and monitor selection

            Bitmap screenshot;

            string windowInfo;

            if (settings.CaptureMode == CaptureMode.RegionSelection)

            {

                // Show region selection form

                using var regionForm = new RegionCaptureForm();

                if (regionForm.ShowDialog() == DialogResult.OK && regionForm.SelectedRegion.Width > 0 && regionForm.SelectedRegion.Height > 0)

                {

                    screenshot = _screenshotService.CaptureRegion(regionForm.SelectedRegion);

                    windowInfo = $"Region Selection: {regionForm.SelectedRegion.Width}x{regionForm.SelectedRegion.Height} at ({regionForm.SelectedRegion.X}, {regionForm.SelectedRegion.Y})";

                }

                else

                {

                    // User cancelled region selection

                    return;

                }

            }

            else if (settings.CaptureMode == CaptureMode.ActiveWindow)

            {

                screenshot = _screenshotService.CaptureActiveWindow();

                var windowInfoObj = _windowCaptureService.GetActiveWindowInfo();

                windowInfo = $"Active Window: {windowInfoObj.ProcessName} - {windowInfoObj.Title}";

            }

            else

            {

                // Use monitor selection for full screen capture

                switch (settings.MonitorSelection)

                {

                    case MonitorSelection.PrimaryMonitor:

                        screenshot = _screenshotService.CapturePrimaryScreen();

                        windowInfo = "Full Screen Capture (Primary Monitor)";

                        break;

                    case MonitorSelection.ActiveWindowMonitor:

                        screenshot = _screenshotService.CaptureActiveWindowMonitor();

                        windowInfo = "Full Screen Capture (Active Window Monitor)";

                        break;

                    case MonitorSelection.SpecificMonitor:

                        if (string.IsNullOrEmpty(settings.SelectedMonitorName))

                        {

                            screenshot = _screenshotService.CapturePrimaryScreen();

                            windowInfo = "Full Screen Capture (Primary Monitor - fallback)";

                        }

                        else

                        {

                            try

                            {

                                screenshot = _screenshotService.CaptureSpecificMonitor(settings.SelectedMonitorName);

                                windowInfo = $"Full Screen Capture ({settings.SelectedMonitorName})";

                            }

                            catch

                            {

                                // Fallback to primary if selected monitor not found

                                screenshot = _screenshotService.CapturePrimaryScreen();

                                windowInfo = "Full Screen Capture (Primary Monitor - fallback)";

                            }

                        }

                        break;

                    default:

                        screenshot = _screenshotService.CapturePrimaryScreen();

                        windowInfo = "Full Screen Capture";

                        break;

                }

            }



            // Show preview if enabled

            if (settings.ShowPreviewBeforeSending)

            {

                using var previewForm = new CapturePreviewForm(screenshot, windowInfo);

                if (previewForm.ShowDialog() != DialogResult.OK)

                {

                    screenshot.Dispose();

                    return;

                }

            }



            // Extract OCR text if enabled (before disposing screenshot)

            string ocrText = string.Empty;

            if (settings.OCREnabled)

            {

                try

                {

                    ocrText = await _ocrService.ExtractTextAsync(screenshot);

                    if (!string.IsNullOrWhiteSpace(ocrText))

                    {

                        _loggingService.LogInfo($"OCR extracted {ocrText.Length} characters of text");

                    }

                }

                catch (Exception ex)

                {

                    _loggingService.LogError($"OCR extraction failed: {ex.Message}");

                }

            }



            var pngBytes = _screenshotService.BitmapToPngBytes(screenshot);

            screenshot.Dispose();



            // Get prompt style from settings

            var promptStyle = settings.DefaultPromptStyle;

            string systemPrompt = _promptGenerator.BuildSystemPrompt(promptStyle);

            string userPrompt = _promptGenerator.BuildUserPrompt(promptStyle);



            // Append OCR text to user prompt if available

            if (!string.IsNullOrWhiteSpace(ocrText))

            {

                userPrompt += $"\n\nExtracted text from screenshot:\n{ocrText}";

            }



            // Get current AI service (provider may have changed)

            var currentAIService = AIServiceFactory.CreateService(settings);

            string text = await currentAIService.GenerateCursorPromptAsync(

                pngBytes,

                systemPrompt,

                userPrompt

            );



            if (string.IsNullOrWhiteSpace(text))

            {

                MessageBox.Show(

                    "No content returned from the model.",

                    "OpenAI",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning

                );

                return;

            }



            Clipboard.SetText(text);

            _settingsService.AddPromptToHistory(text);

            _loggingService.LogInfo($"Prompt generated successfully (length: {text.Length} characters)");



            // Auto-type into Cursor if enabled

            if (settings.AutoTypeIntoCursor)

            {

                if (!_cursorDetectionService.IsCursorRunning())

                {

                    MessageBox.Show(

                        "Cursor is not running. Prompt has been copied to clipboard.",

                        "Cursor Not Found",

                        MessageBoxButtons.OK,

                        MessageBoxIcon.Information

                    );

                }

                else

                {

                    bool shouldType = true;

                    if (settings.RequireConfirmationBeforeTyping)

                    {

                        var result = MessageBox.Show(

                            $"Type this prompt into Cursor?\n\n{text.Substring(0, Math.Min(200, text.Length))}{(text.Length > 200 ? "..." : "")}",

                            "Type into Cursor?",

                            MessageBoxButtons.YesNo,

                            MessageBoxIcon.Question

                        );

                        shouldType = result == DialogResult.Yes;

                    }

                    if (shouldType)

                    {

                        bool typed = await _cursorTypingService.TypeIntoCursorAsync(text);

                        if (typed)

                        {

                            MessageBox.Show(

                                "Prompt has been typed into Cursor.",

                                "Success",

                                MessageBoxButtons.OK,

                                MessageBoxIcon.Information

                            );

                        }

                        else

                        {

                            MessageBox.Show(

                                "Failed to type into Cursor. Prompt has been copied to clipboard.",

                                "Error",

                                MessageBoxButtons.OK,

                                MessageBoxIcon.Warning

                            );

                        }

                    }

                    else

                    {

                        MessageBox.Show(

                            text,

                            "Cursor prompt (copied to clipboard)",

                            MessageBoxButtons.OK,

                            MessageBoxIcon.Information

                        );

                    }

                }

            }

            else

            {

                MessageBox.Show(

                    text,

                    "Cursor prompt (copied to clipboard)",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Information

                );

            }

        }

        catch (Exception ex)

        {

            _loggingService.LogError("Error during hotkey action", ex);

            MessageBox.Show(

                "Error during hotkey action: " + ex.Message,

                "Error",

                MessageBoxButtons.OK,

                MessageBoxIcon.Error

            );

        }

    }



    private Task ProcessUserStories()
    {
        if (_userStoryProcessor == null)
        {
            return Task.CompletedTask;
        }

        if (_userStoryProcessor.IsProcessing)
        {
            MessageBox.Show(
                "User story processing is already in progress.",
                "Processing",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
            return Task.CompletedTask;
        }

        // Confirm before starting
        var result = MessageBox.Show(
            "This will paste all incomplete user stories to Cursor as prompts. Make sure Cursor is open and ready.\n\nDo you want to continue?",
            "Process User Stories",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (result != DialogResult.Yes)
        {
            return Task.CompletedTask;
        }

        UpdateUserStoryMenuItems();

        // Start processing asynchronously
        return Task.Run(async () =>
        {
            try
            {
                await _userStoryProcessor.ProcessAllStoriesAsync(delayBetweenStoriesMs: 3000);
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Error processing user stories: {ex.Message}", ex);
                _syncContext?.Post(_ =>
                {
                    MessageBox.Show(
                        $"Error processing user stories: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    UpdateUserStoryMenuItems();
                }, null);
            }
            finally
            {
                _syncContext?.Post(_ =>
                {
                    UpdateUserStoryMenuItems();
                }, null);
            }
        });
    }

    private void CancelUserStoryProcessing()
    {
        if (_userStoryProcessor != null && _userStoryProcessor.IsProcessing)
        {
            _userStoryProcessor.Cancel();
            _trayIcon.ShowBalloonTip(2000, "Processing", "Cancellation requested...", ToolTipIcon.Info);
        }
    }

    private void UpdateUserStoryMenuItems()
    {
        if (_processUserStoriesItem != null && _cancelProcessingItem != null && _userStoryProcessor != null)
        {
            bool isProcessing = _userStoryProcessor.IsProcessing;
            _processUserStoriesItem.Enabled = !isProcessing;
            _cancelProcessingItem.Enabled = isProcessing;
        }
    }

    private void ExitApplication()

    {

        // Cancel user story processing if active
        if (_userStoryProcessor != null && _userStoryProcessor.IsProcessing)
        {
            _userStoryProcessor.Cancel();
        }

        _trayIcon.Visible = false;

        _hotkeyService.Dispose();

        Application.Exit();

    }



    protected override void Dispose(bool disposing)

    {

        if (disposing)

        {

            _trayIcon.Dispose();

            _hotkeyService.Dispose();

        }

        base.Dispose(disposing);

    }

}
