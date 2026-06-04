using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
namespace ProjectManagementApp.Services;
/// <summary>
/// Helper to show / hide the Windows on-screen touch keyboard (TabTip.exe).
/// Used to give the WPF app a touch-friendly experience on tablets.
/// </summary>
public static class TouchKeyboardHelper
{
    private const string TabTipPath  = @"C:\Program Files\Common Files\Microsoft Shared\ink\TabTip.exe";
    private const string OnScreenKbd = @"C:\Windows\System32\osk.exe";
    public static void Show()
    {
        try
        {
            if (File.Exists(TabTipPath))      Process.Start(TabTipPath);
            else if (File.Exists(OnScreenKbd)) Process.Start(OnScreenKbd);
        }
        catch (Exception ex) { Debug.WriteLine("Touch keyboard show failed: " + ex.Message); }
    }
    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr FindWindow(string lpClassName, string? lpWindowName);
    [DllImport("user32.dll")]
    private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
    private const uint WM_SYSCOMMAND = 0x0112;
    private const int SC_CLOSE = 0xF060;
    public static void Hide()
    {
        try
        {
            var hwnd = FindWindow("IPTip_Main_Window", null);
            if (hwnd != IntPtr.Zero)
                PostMessage(hwnd, WM_SYSCOMMAND, new IntPtr(SC_CLOSE), IntPtr.Zero);
        }
        catch (Exception ex) { Debug.WriteLine("Touch keyboard hide failed: " + ex.Message); }
    }
}
