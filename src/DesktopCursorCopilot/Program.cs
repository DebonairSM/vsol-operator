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

