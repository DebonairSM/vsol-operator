using System;

using System.Diagnostics;

using System.Runtime.InteropServices;

using System.Text;

using System.Windows.Forms;



namespace DesktopCursorCopilot.Services;



public class WindowCaptureService

{

    [DllImport("user32.dll")]

    private static extern IntPtr GetForegroundWindow();



    [DllImport("user32.dll")]

    private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);



    [DllImport("user32.dll")]

    private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);



    [DllImport("user32.dll")]

    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);



    [StructLayout(LayoutKind.Sequential)]

    private struct RECT

    {

        public int Left;

        public int Top;

        public int Right;

        public int Bottom;

    }



    public WindowInfo GetActiveWindowInfo()

    {

        var hWnd = GetForegroundWindow();

        if (hWnd == IntPtr.Zero)

        {

            throw new InvalidOperationException("No active window found.");

        }



        var title = GetWindowTitle(hWnd);

        var bounds = GetWindowBounds(hWnd);

        var processName = GetProcessName(hWnd);



        return new WindowInfo

        {

            Handle = hWnd,

            Title = title,

            Bounds = bounds,

            ProcessName = processName

        };

    }



    private string GetWindowTitle(IntPtr hWnd)

    {

        var sb = new StringBuilder(256);

        GetWindowText(hWnd, sb, sb.Capacity);

        return sb.ToString();

    }



    private System.Drawing.Rectangle GetWindowBounds(IntPtr hWnd)

    {

        GetWindowRect(hWnd, out RECT rect);

        return new System.Drawing.Rectangle(

            rect.Left,

            rect.Top,

            rect.Right - rect.Left,

            rect.Bottom - rect.Top

        );

    }



    private string GetProcessName(IntPtr hWnd)

    {

        GetWindowThreadProcessId(hWnd, out uint processId);

        try

        {

            var process = Process.GetProcessById((int)processId);

            return process.ProcessName;

        }

        catch

        {

            return string.Empty;

        }

    }

}



public class WindowInfo

{

    public IntPtr Handle { get; set; }

    public string Title { get; set; } = string.Empty;

    public System.Drawing.Rectangle Bounds { get; set; }

    public string ProcessName { get; set; } = string.Empty;

}

