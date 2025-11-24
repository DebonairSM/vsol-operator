using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopCursorCopilot.Services;

public class UserStoryPasteService
{
    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool IsIconic(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

    [DllImport("user32.dll")]
    private static extern uint GetCurrentThreadId();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    private const int SW_RESTORE = 9;
    private const int SW_SHOW = 5;

    private readonly CursorDetectionService _cursorDetectionService;
    private readonly LoggingService? _loggingService;

    public UserStoryPasteService(CursorDetectionService cursorDetectionService, LoggingService? loggingService = null)
    {
        _cursorDetectionService = cursorDetectionService ?? throw new ArgumentNullException(nameof(cursorDetectionService));
        _loggingService = loggingService;
    }

    public bool PasteToCursor(string text)
    {
        var handle = _cursorDetectionService.GetCursorWindowHandle();
        if (!handle.HasValue || handle.Value == IntPtr.Zero)
        {
            _loggingService?.LogError("Cursor window handle not found");
            return false;
        }

        try
        {
            // Restore window if minimized
            if (IsIconic(handle.Value))
            {
                ShowWindow(handle.Value, SW_RESTORE);
                Thread.Sleep(200); // Give window time to restore
            }

            // Bring Cursor to foreground with proper thread attachment
            var foregroundThreadId = GetWindowThreadProcessId(handle.Value, out _);
            var currentThreadId = GetCurrentThreadId();

            if (foregroundThreadId != currentThreadId)
            {
                AttachThreadInput(currentThreadId, foregroundThreadId, true);
            }

            SetForegroundWindow(handle.Value);
            ShowWindow(handle.Value, SW_SHOW);
            Thread.Sleep(200); // Give window time to come to foreground

            if (foregroundThreadId != currentThreadId)
            {
                AttachThreadInput(currentThreadId, foregroundThreadId, false);
            }

            // Copy text to clipboard
            Clipboard.SetText(text);
            Thread.Sleep(100); // Ensure clipboard is ready

            // Paste using Ctrl+V
            SendKeys.SendWait("^v");
            Thread.Sleep(300); // Wait for paste to complete

            // Press Enter
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(200); // Wait for Enter to be processed

            _loggingService?.LogInfo($"Successfully pasted prompt to Cursor (length: {text.Length} characters)");
            return true;
        }
        catch (Exception ex)
        {
            _loggingService?.LogError($"Failed to paste to Cursor: {ex.Message}", ex);
            return false;
        }
    }

    public async Task<bool> PasteToCursorAsync(string text)
    {
        return await Task.Run(() => PasteToCursor(text));
    }

    public bool IsCursorAvailable()
    {
        return _cursorDetectionService.IsCursorRunning();
    }
}

