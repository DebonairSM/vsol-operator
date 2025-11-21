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
   ```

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

