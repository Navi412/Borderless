using BorderlessTool.Win32Interop;

namespace BorderlessTool.Core;

/// <summary>
/// Resuelve el rectángulo del monitor asociado a una ventana. Aislado en su
/// propia clase para no tener que tocar esto cuando se añada selección
/// explícita de monitor (funcionalidad posterior).
/// </summary>
internal static class MonitorHelper
{
    public static RECT GetMonitorBounds(nint hWnd)
    {
        nint monitor = NativeMethods.MonitorFromWindow(hWnd, MonitorFlags.MONITOR_DEFAULTTONEAREST);

        var info = MONITORINFO.Create();
        NativeMethods.GetMonitorInfo(monitor, ref info);

        return info.rcMonitor;
    }
}
