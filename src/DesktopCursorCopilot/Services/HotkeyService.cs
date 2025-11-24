using System;

using System.Runtime.InteropServices;

using System.Windows.Forms;

using DesktopCursorCopilot.Domain;



namespace DesktopCursorCopilot.Services;



public class HotkeyService : NativeWindow, IDisposable

{

    private const int WM_HOTKEY = 0x0312;

    private const int HOTKEY_ID = 0xC001;



    private const uint MOD_ALT = 0x0001;

    private const uint MOD_CONTROL = 0x0002;

    private const uint MOD_SHIFT = 0x0004;

    private const uint MOD_WIN = 0x0008;



    [DllImport("user32.dll")]

    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);



    [DllImport("user32.dll")]

    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);



    private bool _isRegistered = false;

    private HotkeyModifiers _currentModifiers;

    private Keys _currentKey;



    public event EventHandler? HotkeyPressed;



    public HotkeyService()

    {

        CreateHandle(new CreateParams());

    }



    public void Register(HotkeyModifiers modifiers, Keys key)

    {

        // Unregister existing hotkey if registered

        if (_isRegistered)

        {

            Unregister();

        }



        uint modFlags = ConvertModifiers(modifiers);

        uint vk = (uint)key;



        bool registered = RegisterHotKey(Handle, HOTKEY_ID, modFlags, vk);



        if (!registered)

        {

            throw new InvalidOperationException($"Unable to register global hotkey {GetHotkeyString(modifiers, key)}. It may be in use by another application.");

        }



        _isRegistered = true;

        _currentModifiers = modifiers;

        _currentKey = key;

    }



    public void Unregister()

    {

        if (_isRegistered)

        {

            UnregisterHotKey(Handle, HOTKEY_ID);

            _isRegistered = false;

        }

    }



    private uint ConvertModifiers(HotkeyModifiers modifiers)

    {

        uint result = 0;

        if ((modifiers & HotkeyModifiers.Alt) != 0) result |= MOD_ALT;

        if ((modifiers & HotkeyModifiers.Control) != 0) result |= MOD_CONTROL;

        if ((modifiers & HotkeyModifiers.Shift) != 0) result |= MOD_SHIFT;

        if ((modifiers & HotkeyModifiers.Win) != 0) result |= MOD_WIN;

        return result;

    }



    private string GetHotkeyString(HotkeyModifiers modifiers, Keys key)

    {

        var parts = new System.Collections.Generic.List<string>();

        if ((modifiers & HotkeyModifiers.Control) != 0) parts.Add("Ctrl");

        if ((modifiers & HotkeyModifiers.Alt) != 0) parts.Add("Alt");

        if ((modifiers & HotkeyModifiers.Shift) != 0) parts.Add("Shift");

        if ((modifiers & HotkeyModifiers.Win) != 0) parts.Add("Win");

        parts.Add(key.ToString());

        return string.Join(" + ", parts);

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

