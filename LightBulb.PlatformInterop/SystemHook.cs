using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using LightBulb.PlatformInterop.Internal;

namespace LightBulb.PlatformInterop;

public partial class SystemHook(nint handle, Delegate winEventProc) : NativeResource(handle)
{
    // We only need the reference to the delegate to prevent it from being garbage collected too early
    // ReSharper disable once UnusedMember.Local
    private readonly Delegate _winEventProc = winEventProc;

    protected override void Dispose(bool disposing)
    {
        if (!NativeMethods.UnhookWinEvent(Handle))
        {
            Debug.WriteLine(
                $"Failed to dispose system hook #{Handle}. "
                    + $"Error {Marshal.GetLastWin32Error()}."
            );
        }
    }
}

public partial class SystemHook
{
    public static SystemHook? TryRegister(int hookId, Action<nint, int> callback)
    {
        var proc = new WinEventProc((_, _, hWnd, idObject, _, _, _) => callback(hWnd, idObject));

        var handle = NativeMethods.SetWinEventHook((uint)hookId, (uint)hookId, 0, proc, 0, 0, 0);
        if (handle == 0)
        {
            Debug.WriteLine(
                $"Failed to register system hook #{hookId}. "
                    + $"Error {Marshal.GetLastWin32Error()}."
            );

            return null;
        }

        return new SystemHook(handle, proc);
    }

    public static SystemHook? TryRegister(int hookId, Action callback) =>
        TryRegister(hookId, (_, _) => callback());
}

public partial class SystemHook
{
    public static class ObjectIds
    {
        public static int Window => 0;
    }
}

public partial class SystemHook
{
    public static class Ids
    {
        public static int ForegroundWindowChanged => 3;
        public static int ObjectLocationChanged => 0x800B;
    }
}
