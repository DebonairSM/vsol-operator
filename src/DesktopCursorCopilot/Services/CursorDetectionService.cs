using System;
using System.Diagnostics;
using System.Linq;

namespace DesktopCursorCopilot.Services;

public class CursorDetectionService
{
    public bool IsCursorRunning()
    {
        try
        {
            var processes = Process.GetProcessesByName("Cursor");
            return processes.Length > 0;
        }
        catch
        {
            return false;
        }
    }

    public IntPtr? GetCursorWindowHandle()
    {
        try
        {
            var processes = Process.GetProcessesByName("Cursor");
            if (processes.Length == 0)
            {
                return null;
            }

            // Get the main window handle of the first Cursor process
            var process = processes.FirstOrDefault(p => p.MainWindowHandle != IntPtr.Zero);
            return process?.MainWindowHandle;
        }
        catch
        {
            return null;
        }
    }
}

