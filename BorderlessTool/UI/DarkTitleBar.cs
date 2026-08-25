using BorderlessTool.Win32Interop;

namespace BorderlessTool.UI;

/// <summary>
/// Pide al DWM que pinte el marco no-cliente (título + bordes) de nuestra
/// propia ventana en modo oscuro, para que combine con el resto de la UI.
/// </summary>
internal static class DarkTitleBar
{
    public static void Enable(nint handle)
    {
        int useDarkMode = 1;
        DwmNativeMethods.DwmSetWindowAttribute(
            handle,
            DwmNativeMethods.DWMWA_USE_IMMERSIVE_DARK_MODE,
            ref useDarkMode,
            sizeof(int));
    }
}
