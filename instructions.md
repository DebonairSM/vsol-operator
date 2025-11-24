## 1. Folder structure

```text
desktop-cursor-copilot/
  README.md
  src/
    DesktopCursorCopilot/
      DesktopCursorCopilot.csproj
      Program.cs
      AppConfig.cs
      UI/
        TrayAppContext.cs
      Services/
        HotkeyService.cs
        ScreenshotService.cs
        OpenAIService.cs
      Domain/
        CursorPromptGenerator.cs
```

---

## 2. `README.md`

````markdown
# Desktop Cursor Copilot

A small Windows tray app that:

- Listens for a global hotkey `Ctrl + Shift + Space`
- Captures the current primary screen as a PNG
- Sends the screenshot to an OpenAI vision model
- Generates a concise prompt intended for Cursor IDE usage
- Copies the result to the clipboard and shows it in a popup

You can then paste the generated prompt into Cursor, VS Code, or any editor.

This project is intentionally simple, so it is easy to extend. You can later add:

- Active window capture instead of full screen
- Per application allowlists
- Automatic typing into Cursor with a confirmation dialog
- Local configuration UI for different prompt styles

---

## Requirements

- Windows 10 or later
- .NET 8 SDK
- An OpenAI API key with access to a vision capable model

---

## Setup

1. Clone this repository

   ```bash
   git clone https://github.com/your-account/desktop-cursor-copilot.git
   cd desktop-cursor-copilot/src/DesktopCursorCopilot
````

2. Set the OpenAI API key as an environment variable:

   ```powershell
   setx OPENAI_API_KEY "your_api_key_here"
   ```

   Restart the terminal or log out and back in if needed.

   Alternatively, you can hardcode the key in `AppConfig.cs` (not recommended).

3. Optionally change the model in `AppConfig.cs`
   Default is `gpt-4o-mini`, which supports vision.

4. Build and run

   ```bash
   dotnet build
   dotnet run
   ```

   Or open `DesktopCursorCopilot.csproj` in Visual Studio and run from there.

---

## Usage

* After starting the app, it will live in the system tray.
* Press `Ctrl + Shift + Space` to trigger the flow:

  * The app captures the primary screen.
  * The screenshot is sent to the OpenAI API with a system prompt that asks for a concise Cursor style prompt.
  * The response is copied to the clipboard.
  * A message box shows the generated text.

Paste the text into Cursor and refine it there as needed.

---

## Safety notes

* This sample sends a full screen screenshot to the OpenAI API.
  Consider adding:

  * Application allowlists
  * Domains or regions you never capture
  * A confirmation dialog that describes what will be sent

This template is intentionally small so that safety policies can be added in a way that matches your environment and threat model.

---

## Extending the project

Some ideas to extend:

* Capture only the active window
* Add a small settings dialog reachable by tray icon menu
* Make multiple prompt styles, for example:

  * "Explain this code"
  * "Write tests for this file"
  * "Refactor and modernize this logic"
* Integrate with other tools such as voice input or OCR

````

---

## 3. `DesktopCursorCopilot.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <ApplicationIcon />
    <AssemblyName>DesktopCursorCopilot</AssemblyName>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="System.Drawing.Common" Version="8.0.0" />
  </ItemGroup>

</Project>
````

---

## 4. `AppConfig.cs`

Simple central place for config values.

```csharp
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
```

---

## 5. `Program.cs`

Entry point that wires up the tray context.

```csharp
using System;
using System.Windows.Forms;
using DesktopCursorCopilot.Services;
using DesktopCursorCopilot.UI;
using DesktopCursorCopilot.Domain;

namespace DesktopCursorCopilot;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        if (string.IsNullOrWhiteSpace(AppConfig.OpenAIApiKey))
        {
            MessageBox.Show(
                "OPENAI_API_KEY is not set. Set it as an environment variable or in AppConfig.",
                "Configuration error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
            return;
        }

        var hotkeyService = new HotkeyService();
        var screenshotService = new ScreenshotService();
        var openAIService = new OpenAIService(AppConfig.OpenAIApiKey!, AppConfig.OpenAIModel);
        var promptGenerator = new CursorPromptGenerator();

        var trayContext = new TrayAppContext(
            hotkeyService,
            screenshotService,
            openAIService,
            promptGenerator
        );

        Application.Run(trayContext);
    }
}
```

---

## 6. `UI/TrayAppContext.cs`

Tray icon plus orchestration of the hotkey flow.

```csharp
using System;
using System.Drawing;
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
    private readonly OpenAIService _openAIService;
    private readonly CursorPromptGenerator _promptGenerator;

    public TrayAppContext(
        HotkeyService hotkeyService,
        ScreenshotService screenshotService,
        OpenAIService openAIService,
        CursorPromptGenerator promptGenerator)
    {
        _hotkeyService = hotkeyService;
        _screenshotService = screenshotService;
        _openAIService = openAIService;
        _promptGenerator = promptGenerator;

        _trayIcon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Visible = true,
            Text = "Desktop Cursor Copilot",
            ContextMenuStrip = BuildContextMenu()
        };

        _hotkeyService.HotkeyPressed += HotkeyService_HotkeyPressed;

        try
        {
            _hotkeyService.Register();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Failed to register hotkey: " + ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private ContextMenuStrip BuildContextMenu()
    {
        var menu = new ContextMenuStrip();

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

        var exitItem = new ToolStripMenuItem("Exit");
        exitItem.Click += (_, _) => ExitApplication();

        menu.Items.Add(aboutItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(exitItem);

        return menu;
    }

    private async void HotkeyService_HotkeyPressed(object? sender, EventArgs e)
    {
        try
        {
            using var screenshot = _screenshotService.CapturePrimaryScreen();
            var pngBytes = _screenshotService.BitmapToPngBytes(screenshot);

            string systemPrompt = _promptGenerator.BuildSystemPrompt();
            string userPrompt = _promptGenerator.BuildUserPrompt();

            string text = await _openAIService.GenerateCursorPromptAsync(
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

            MessageBox.Show(
                text,
                "Cursor prompt (copied to clipboard)",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Error during hotkey action: " + ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void ExitApplication()
    {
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
```

---

## 7. `Services/HotkeyService.cs`

Global hotkey logic using Win32. Uses `Ctrl + Shift + Space`.

```csharp
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DesktopCursorCopilot.Services;

public class HotkeyService : NativeWindow, IDisposable
{
    private const int WM_HOTKEY = 0x0312;
    private const int HOTKEY_ID = 0xC001;

    private const uint MOD_CONTROL = 0x0002;
    private const uint MOD_SHIFT = 0x0004;
    private const uint VK_SPACE = 0x20;

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public event EventHandler? HotkeyPressed;

    public HotkeyService()
    {
        CreateHandle(new CreateParams());
    }

    public void Register()
    {
        bool registered = RegisterHotKey(
            Handle,
            HOTKEY_ID,
            MOD_CONTROL | MOD_SHIFT,
            VK_SPACE
        );

        if (!registered)
        {
            throw new InvalidOperationException("Unable to register global hotkey Ctrl + Shift + Space.");
        }
    }

    public void Unregister()
    {
        UnregisterHotKey(Handle, HOTKEY_ID);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
        {
            HotkeyPressed?.Invoke(this, EventArgs.Empty);
        }

        base.WndProc(ref m);
    }

    public void Dispose()
    {
        Unregister();
        DestroyHandle();
    }
}
```

---

## 8. `Services/ScreenshotService.cs`

Full primary screen capture for now.

```csharp
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace DesktopCursorCopilot.Services;

public class ScreenshotService
{
    public Bitmap CapturePrimaryScreen()
    {
        var bounds = Screen.PrimaryScreen.Bounds;

        var bmp = new Bitmap(bounds.Width, bounds.Height);
        using (var g = Graphics.FromImage(bmp))
        {
            g.CopyFromScreen(bounds.Left, bounds.Top, 0, 0, bounds.Size);
        }

        return bmp;
    }

    public byte[] BitmapToPngBytes(Bitmap bitmap)
    {
        using var ms = new MemoryStream();
        bitmap.Save(ms, ImageFormat.Png);
        return ms.ToArray();
    }
}
```

---

## 9. `Services/OpenAIService.cs`

Chat Completions call with image input.

```csharp
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DesktopCursorCopilot.Services;

public class OpenAIService
{
    private readonly string _apiKey;
    private readonly string _model;
    private readonly HttpClient _httpClient;

    public OpenAIService(string apiKey, string model)
    {
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        _model = model ?? throw new ArgumentNullException(nameof(model));

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://api.openai.com/v1/")
        };
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _apiKey);
    }

    public async Task<string> GenerateCursorPromptAsync(
        byte[] pngBytes,
        string systemPrompt,
        string userPrompt)
    {
        if (pngBytes == null || pngBytes.Length == 0)
        {
            throw new ArgumentException("PNG bytes are required.", nameof(pngBytes));
        }

        string base64Image = Convert.ToBase64String(pngBytes);
        string dataUrl = "data:image/png;base64," + base64Image;

        var payload = new
        {
            model = _model,
            messages = new object[]
            {
                new
                {
                    role = "system",
                    content = systemPrompt
                },
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new
                        {
                            type = "text",
                            text = userPrompt
                        },
                        new
                        {
                            type = "image_url",
                            image_url = new
                            {
                                url = dataUrl
                            }
                        }
                    }
                }
            }
        };

        string json = JsonSerializer.Serialize(payload);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await _httpClient.PostAsync("chat/completions", content);
        string responseJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"OpenAI API error ({response.StatusCode}): {responseJson}"
            );
        }

        using var doc = JsonDocument.Parse(responseJson);
        var root = doc.RootElement;

        if (!root.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)
        {
            return string.Empty;
        }

        var message = choices[0].GetProperty("message");
        string? text = message.GetProperty("content").GetString();

        return text ?? string.Empty;
    }
}
```

---

## 10. `Domain/CursorPromptGenerator.cs`

Central place to tune how the LLM is instructed.

```csharp
namespace DesktopCursorCopilot.Domain;

public class CursorPromptGenerator
{
    public string BuildSystemPrompt()
    {
        return
            "You are a helpful coding assistant focused on creating prompts for Cursor IDE. " +
            "The user is working on code or a related task on their screen. " +
            "You will see a screenshot and must return a single concise prompt that the user can paste into Cursor. " +
            "Do not include explanations of what you are doing in the answer. " +
            "Answer only with the prompt itself.";
    }

    public string BuildUserPrompt()
    {
        return
            "Look at this screenshot of my current development environment. " +
            "Generate a short but precise prompt I can paste into Cursor to get useful help " +
            "for the work shown on screen. " +
            "If you can infer the language or framework, mention it in the prompt. " +
            "Focus on what would move the work forward in a practical way.";
    }
}
```

---

This is a full minimal skeleton. You can drop it into a repo, open in Visual Studio, set the API key, and start iterating.

From here, the fun part is customization: adding active window capture, per app rules, or specialized prompt generators like “write tests for this file”, “explain that error”, or “refactor this function into a cleaner pattern”.
