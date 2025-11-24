# Desktop Cursor Copilot

A Windows tray application that captures screenshots and generates Cursor IDE prompts using OpenAI's vision models.

## Features

- **Global Hotkey**: Press `Ctrl + Shift + Space` to capture and generate prompts
- **Flexible Capture Modes**: 
  - Full screen capture
  - Active window capture
- **Multiple Prompt Styles**:
  - General (default)
  - Explain Code
  - Write Tests
  - Refactor
- **Application Filtering**: 
  - Allowlist/blocklist applications by process name or window title
  - Optional confirmation dialogs for blocked apps
- **Settings Dialog**: Comprehensive configuration UI accessible from the tray icon
- **Safety Features**:
  - Preview dialog before sending screenshots to API
  - Application filtering to prevent capturing sensitive windows
- **Persistent Configuration**: Settings saved to AppData folder

---

## Requirements

- Windows 10 or later
- .NET 8 SDK
- An OpenAI API key with access to a vision-capable model (e.g., `gpt-4o-mini`, `gpt-4o`, `gpt-4-turbo`)

---

## Setup

1. Clone this repository

   ```bash
   git clone https://github.com/your-account/desktop-cursor-copilot.git
   cd desktop-cursor-copilot/src/DesktopCursorCopilot
   ```

2. Set the OpenAI API key (choose one method):

   **Option A: .env File (Recommended for Development)**
   
   Create a `.env` file in the `src/DesktopCursorCopilot/` directory:
   ```
   OPENAI_API_KEY=your_api_key_here
   ```
   
   The application will automatically load this file when starting. This method is ideal for development as the key stays in your project directory.

   **Option B: Environment Variable**
   ```powershell
   setx OPENAI_API_KEY "your_api_key_here"
   ```
   Restart the terminal or log out and back in if needed.

   **Option C: Settings Dialog**
   - Run the application
   - Right-click the tray icon (or double-click it)
   - Select "Settings"
   - Enter your API key in the General tab

3. Build and run

   ```bash
   dotnet build
   dotnet run
   ```

   Or open `DesktopCursorCopilot.csproj` in Visual Studio and run from there.

---

## Usage

### Basic Usage

1. After starting the app, it will appear in the system tray (check the notification area if you don't see it immediately).
   - A balloon notification will appear when the app starts
   - Right-click the tray icon to access the menu
   - Double-click the tray icon to open Settings
2. Press `Ctrl + Shift + Space` to trigger the capture flow:
   - The app captures the screen (full screen or active window, based on settings)
   - If preview is enabled, a preview dialog appears
   - The screenshot is sent to the OpenAI API
   - A prompt is generated based on your selected prompt style
   - The prompt is copied to the clipboard
   - A message box shows the generated text

3. Paste the text into Cursor, VS Code, or any editor and refine as needed.

### Settings

Right-click the tray icon and select "Settings" to configure:

**General Tab:**
- OpenAI Model: Select which vision model to use
- API Key: Set or update your OpenAI API key
- Default Prompt Style: Choose the default prompt style

**Capture Tab:**
- Capture Mode: Choose between Full Screen or Active Window
- Show preview before sending: Enable/disable preview dialog
- Require confirmation for blocked apps: Enable/disable confirmation dialogs

**Applications Tab:**
- Allowed Applications: List of applications that are allowed (leave empty to allow all)
- Blocked Applications: List of applications that are blocked from capture
- Add applications by process name or window title

### Prompt Styles

Access prompt styles from the tray icon context menu:

- **General**: Creates a general-purpose prompt for the work shown on screen
- **Explain Code**: Generates prompts focused on explaining code
- **Write Tests**: Generates prompts for creating test coverage
- **Refactor**: Generates prompts for refactoring and modernizing code

You can also set a default prompt style in Settings.

---

## Safety Notes

This application sends screenshots to the OpenAI API. Consider the following safety features:

- **Application Filtering**: Use the allowlist/blocklist to prevent capturing sensitive applications (email, banking, etc.)
- **Preview Dialog**: Enable preview to see exactly what will be sent before it's transmitted
- **Confirmation Dialogs**: Enable confirmation prompts for blocked applications to prevent accidental captures

Settings are stored locally in your AppData folder and never transmitted except to OpenAI's API.

---

## Configuration File Location

Settings are stored in:
```
%APPDATA%\DesktopCursorCopilot\settings.json
```

You can edit this file directly if needed, or use the Settings dialog in the application.

---

## Extending the Project

The project is structured to be easily extensible. Some ideas for further enhancements:

- Custom hotkey configuration
- Additional prompt styles
- Integration with other AI providers
- OCR capabilities for text extraction
- Voice input support
- Multi-monitor support improvements
- Custom tray icon
- Logging and audit trails

---

## Troubleshooting

**Hotkey not working:**
- Ensure no other application is using `Ctrl + Shift + Space`
- Restart the application

**API errors:**
- Verify your API key is correct in Settings
- Check that your OpenAI account has access to vision models
- Ensure you have sufficient API credits

**Active window capture not working:**
- Some applications may block window capture
- Try using full screen capture mode instead

**Settings not saving:**
- Check that you have write permissions to `%APPDATA%\DesktopCursorCopilot`
- Ensure the application has proper permissions

---

## License

This project is provided as-is for personal use.
