using System;

using System.Drawing;

using System.Drawing.Imaging;

using System.IO;

using System.Linq;

using System.Windows.Forms;



namespace DesktopCursorCopilot.Services;



public class ScreenshotService

{

    private readonly WindowCaptureService _windowCaptureService;



    public ScreenshotService(WindowCaptureService windowCaptureService)

    {

        _windowCaptureService = windowCaptureService ?? throw new ArgumentNullException(nameof(windowCaptureService));

    }



    public Bitmap CapturePrimaryScreen()

    {

        var primaryScreen = Screen.PrimaryScreen ?? throw new InvalidOperationException("No primary screen found.");

        return CaptureScreen(primaryScreen);

    }

    public Bitmap CaptureScreen(Screen screen)

    {

        if (screen == null) throw new ArgumentNullException(nameof(screen));

        var bounds = screen.Bounds;

        var bmp = new Bitmap(bounds.Width, bounds.Height);

        using (var g = Graphics.FromImage(bmp))

        {

            g.CopyFromScreen(bounds.Left, bounds.Top, 0, 0, bounds.Size);

        }

        return bmp;

    }

    public Bitmap CaptureActiveWindowMonitor()

    {

        var activeWindow = _windowCaptureService.GetActiveWindowInfo();

        var windowBounds = activeWindow.Bounds;

        var windowCenter = new Point(windowBounds.Left + windowBounds.Width / 2, windowBounds.Top + windowBounds.Height / 2);

        var monitor = Screen.FromPoint(windowCenter);

        return CaptureScreen(monitor);

    }

    public Bitmap CaptureSpecificMonitor(string monitorName)

    {

        var screens = Screen.AllScreens;

        var screen = screens.FirstOrDefault(s => s.DeviceName == monitorName);

        if (screen == null)

        {

            throw new InvalidOperationException($"Monitor '{monitorName}' not found.");

        }

        return CaptureScreen(screen);

    }

    public Bitmap CaptureRegion(Rectangle region)

    {

        var bmp = new Bitmap(region.Width, region.Height);

        using (var g = Graphics.FromImage(bmp))

        {

            g.CopyFromScreen(region.Left, region.Top, 0, 0, region.Size);

        }

        return bmp;

    }



    public Bitmap CaptureActiveWindow()

    {

        var windowInfo = _windowCaptureService.GetActiveWindowInfo();

        var bounds = windowInfo.Bounds;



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

