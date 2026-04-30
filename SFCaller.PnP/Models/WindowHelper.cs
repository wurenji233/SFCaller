using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

public static class WindowHelper
{

    [DllImport("user32.dll")]
    public static extern bool MessageBeep(uint uType);
    [DllImport("dwmapi.dll", PreserveSig = true)]
    public static extern int DwmSetWindowAttribute(IntPtr hwnd,int dwAttribute,ref int pvAttribute,int cbAttribute);
    
    public enum DwmWindowCornerPreference
    {
        DWMWCP_DEFAULT = 0,
        DWMWCP_DONOTROUND = 1,
        DWMWCP_ROUND = 2,
        DWMWCP_ROUNDSMALL = 3
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct WindowCompositionAttributeData
    {
        public int Attribute;
        public IntPtr Data;
        public int SizeOfData;
    }

    public static void SetWindowCorner(Window window, DwmWindowCornerPreference preference)
    {
        var hwnd = new WindowInteropHelper(window).Handle;
        int pref = (int)preference;
        DwmSetWindowAttribute(hwnd, 33, ref pref, sizeof(int)); // DWMWA_WINDOW_CORNER_PREFERENCE = 33
    }



    public static void EnableFluentWindow(Window window)
    {
        SetWindowCorner(window, DwmWindowCornerPreference.DWMWCP_ROUND);
    }
}