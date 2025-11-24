using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopCursorCopilot.Services;

public class CursorTypingService
{
    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool IsIconic(IntPtr hWnd);

    private const int SW_RESTORE = 9;

    private readonly CursorDetectionService _cursorDetectionService;

    public CursorTypingService(CursorDetectionService cursorDetectionService)
    {
        _cursorDetectionService = cursorDetectionService ?? throw new ArgumentNullException(nameof(cursorDetectionService));
    }

    public bool TypeIntoCursor(string text)
    {
        var handle = _cursorDetectionService.GetCursorWindowHandle();
        if (!handle.HasValue || handle.Value == IntPtr.Zero)
        {
            return false;
        }

        try
        {
            // Restore window if minimized
            if (IsIconic(handle.Value))
            {
                ShowWindow(handle.Value, SW_RESTORE);
                Thread.Sleep(100); // Give window time to restore
            }

            // Bring Cursor to foreground
            SetForegroundWindow(handle.Value);
            Thread.Sleep(100); // Give window time to come to foreground

            // Type the text using SendKeys
            SendKeys.SendWait(text);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> TypeIntoCursorAsync(string text)
    {
        return await Task.Run(() => TypeIntoCursor(text));
    }
}

