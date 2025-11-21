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

