using System.Runtime.InteropServices;

namespace BorderlessTool.Win32Interop;

/// <summary>
/// Wrapper fino sobre dwmapi.dll. A diferencia de NativeMethods (que actúa
/// sobre ventanas ajenas), esto solo se usa para pedirle al Desktop Window
/// Manager que dibuje el propio marco no-cliente de nuestra ventana (título,
/// bordes) en modo oscuro. Se separa en su propio archivo por ser una DLL
/// y una responsabilidad distintas.
/// </summary>
internal static class DwmNativeMethods
{
    // Índice de atributo: activa/desactiva el modo oscuro del marco nativo
    // (título + bordes). Disponible desde Windows 10 20H1 (build 18985+).
    public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

    [DllImport("dwmapi.dll", PreserveSig = true)]
    public static extern int DwmSetWindowAttribute(
        nint hwnd,
        int dwAttribute,
        ref int pvAttribute,
        int cbAttribute);
}
