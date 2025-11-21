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

