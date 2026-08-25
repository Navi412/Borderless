using System.Diagnostics;
using System.Text;
using BorderlessTool.Win32Interop;

namespace BorderlessTool.Core;

/// <summary>
/// Enumera las ventanas top-level "reales" del sistema: visibles, con
/// título, y sin dueño (descarta tooltips/popups internos de otra ventana).
/// </summary>
internal static class WindowEnumerator
{
    public static List<ManagedWindow> GetTopLevelWindows()
    {
        var result = new List<ManagedWindow>();

        // El delegado se mantiene vivo por esta variable local mientras dura
        // la llamada síncrona a EnumWindows; no hace falta fijarlo aparte.
        bool Callback(nint hWnd, nint _)
        {
            if (!NativeMethods.IsWindowVisible(hWnd))
                return true;

            if (NativeMethods.GetWindow(hWnd, GetWindowCmd.GW_OWNER) != 0)
                return true; // es propiedad de otra ventana: no es un top-level "real"

            int length = NativeMethods.GetWindowTextLength(hWnd);
            if (length == 0)
                return true; // sin título, no interesa listarla

            var sb = new StringBuilder(length + 1);
            NativeMethods.GetWindowText(hWnd, sb, sb.Capacity);

            NativeMethods.GetWindowThreadProcessId(hWnd, out uint pid);

            result.Add(new ManagedWindow(hWnd, sb.ToString(), GetProcessName(pid)));
            return true;
        }

        NativeMethods.EnumWindows(Callback, 0);
        return result;
    }

    private static string GetProcessName(uint pid)
    {
        try
        {
            using var process = Process.GetProcessById((int)pid);
            return process.ProcessName;
        }
        catch (ArgumentException)
        {
            // El proceso murió entre GetWindowThreadProcessId y GetProcessById.
            return "?";
        }
    }
}
