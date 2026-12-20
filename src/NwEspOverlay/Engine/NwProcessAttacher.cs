using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using NwEspOverlay.Shared.Config;

namespace NwEspOverlay.Engine;

public sealed class NwProcessAttacher
{
    private const uint PROCESS_ALL_ACCESS = 0x1F0FFF;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadProcessMemory(IntPtr handle, IntPtr address, byte[] buffer, int size, out int read);

    private readonly NwConfig _config;
    private IntPtr _handle = IntPtr.Zero;

    public int Pid { get; private set; }
    public IntPtr ModuleBase { get; private set; }
    public bool IsAttached => _handle != IntPtr.Zero;

    public NwProcessAttacher(NwConfig config) => _config = config;

    public void Attach()
    {
        var procs = Process.GetProcessesByName(_config.GameProcessName);
        if (procs.Length == 0)
            throw new InvalidOperationException($"NewWorld process '{_config.GameProcessName}' not running");

        Pid = procs[0].Id;
        _handle = OpenProcess(PROCESS_ALL_ACCESS, false, Pid);
        if (_handle == IntPtr.Zero)
            throw new InvalidOperationException("OpenProcess failed - run as administrator");

        ModuleBase = procs[0].MainModule?.BaseAddress ?? IntPtr.Zero;
    }

    public byte[] ReadBytes(IntPtr address, int size)
    {
        var buf = new byte[size];
        if (!ReadProcessMemory(_handle, address, buf, size, out var read) || read != size)
            throw new InvalidOperationException($"RPM failed at 0x{address.ToInt64():X}");
        return buf;
    }

    public void Detach()
    {
        if (_handle != IntPtr.Zero)
        {
            CloseHandle(_handle);
            _handle = IntPtr.Zero;
        }
    }
}