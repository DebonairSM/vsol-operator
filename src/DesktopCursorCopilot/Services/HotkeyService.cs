using System;

using System.Runtime.InteropServices;

using System.Windows.Forms;



namespace DesktopCursorCopilot.Services;



public class HotkeyService : NativeWindow, IDisposable

{

    private const int WM_HOTKEY = 0x0312;

    private const int HOTKEY_ID = 0xC001;



    private const uint MOD_CONTROL = 0x0002;

    private const uint MOD_SHIFT = 0x0004;

    private const uint VK_SPACE = 0x20;



    [DllImport("user32.dll")]

    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);



    [DllImport("user32.dll")]

    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);



    public event EventHandler? HotkeyPressed;



    public HotkeyService()

    {

        CreateHandle(new CreateParams());

    }



    public void Register()

    {

        bool registered = RegisterHotKey(

            Handle,

            HOTKEY_ID,

            MOD_CONTROL | MOD_SHIFT,

            VK_SPACE

        );



        if (!registered)

        {

            throw new InvalidOperationException("Unable to register global hotkey Ctrl + Shift + Space.");

        }

    }



    public void Unregister()

    {

        UnregisterHotKey(Handle, HOTKEY_ID);

    }



    protected override void WndProc(ref Message m)

    {

        if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)

        {

            HotkeyPressed?.Invoke(this, EventArgs.Empty);

        }



        base.WndProc(ref m);

    }



    public void Dispose()

    {

        Unregister();

        DestroyHandle();

    }

}

