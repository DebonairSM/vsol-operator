using System.Collections.Generic;

using System.Windows.Forms;



namespace DesktopCursorCopilot.Domain;



public class AppSettings

{

    public AIProvider AIProvider { get; set; } = AIProvider.OpenAI;

    public string OpenAIModel { get; set; } = "gpt-4o-mini";

    public string? OpenAIApiKey { get; set; }

    public string? AnthropicApiKey { get; set; }

    public string AnthropicModel { get; set; } = "claude-3-5-sonnet-20241022";



    public CaptureMode CaptureMode { get; set; } = CaptureMode.FullScreen;



    public PromptStyle DefaultPromptStyle { get; set; } = PromptStyle.General;



    public List<string> AllowedApplications { get; set; } = new List<string>();



    public List<string> BlockedApplications { get; set; } = new List<string>();



    public bool ShowPreviewBeforeSending { get; set; } = false;



    public bool RequireConfirmationForBlockedApps { get; set; } = true;

    public bool AutoTypeIntoCursor { get; set; } = false;

    public bool RequireConfirmationBeforeTyping { get; set; } = true;

    public HotkeyModifiers HotkeyModifiers { get; set; } = HotkeyModifiers.Control | HotkeyModifiers.Shift;

    public Keys HotkeyKey { get; set; } = Keys.Space;

    public bool LoggingEnabled { get; set; } = true;

    public LogLevel LogLevel { get; set; } = LogLevel.Info;

    public MonitorSelection MonitorSelection { get; set; } = MonitorSelection.PrimaryMonitor;

    public string? SelectedMonitorName { get; set; }

    public List<string> PromptHistory { get; set; } = new List<string>();

    public int MaxPromptHistorySize { get; set; } = 10;

    public bool OCREnabled { get; set; } = false;

}



public enum CaptureMode

{

    FullScreen,

    ActiveWindow,

    RegionSelection

}



[Flags]

public enum HotkeyModifiers

{

    None = 0,

    Alt = 1,

    Control = 2,

    Shift = 4,

    Win = 8

}



public enum LogLevel

{

    Info = 0,

    Warning = 1,

    Error = 2

}

public enum MonitorSelection

{

    PrimaryMonitor,

    ActiveWindowMonitor,

    SpecificMonitor

}

public enum AIProvider

{

    OpenAI,

    Anthropic

}

