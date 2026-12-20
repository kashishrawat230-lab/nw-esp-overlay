using System;
using System.Runtime.InteropServices;

namespace NwEspOverlay.Native;

public sealed class OverlayOverlayHook
{
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOACTIVATE = 0x0010;

    private readonly IntPtr _overlayHandle;

    public OverlayOverlayHook(IntPtr overlayHandle) => _overlayHandle = overlayHandle;

    public void KeepOnTop()
    {
        if (_overlayHandle == IntPtr.Zero) return;
        SetWindowPos(_overlayHandle, IntPtr.Zero, 0, 0, 0, 0, SWP_NOSIZE | SWP_NOMOVE | SWP_NOACTIVATE);
    }
}