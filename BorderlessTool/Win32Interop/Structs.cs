using System.Runtime.InteropServices;

namespace BorderlessTool.Win32Interop;

/// <summary>
/// Equivalente gestionado de la struct RECT de Win32 (4 x LONG = 4 x int).
/// LayoutKind.Sequential asegura que el marshaler respete el mismo orden
/// de campos que la struct nativa, byte a byte.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct RECT
{
    public int Left;
    public int Top;
    public int Right;
    public int Bottom;

    public readonly int Width => Right - Left;
    public readonly int Height => Bottom - Top;
}

/// <summary>
/// Equivalente gestionado de MONITORINFO. cbSize debe rellenarse con el
/// tamaño de la struct antes de pasarla a GetMonitorInfo: es el patrón
/// habitual en Win32 para que la API valide qué versión de la struct recibe.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct MONITORINFO
{
    public int cbSize;
    public RECT rcMonitor; // área total del monitor (lo que necesitamos para el borderless)
    public RECT rcWork;    // área de trabajo, descontando la barra de tareas
    public uint dwFlags;

    public static MONITORINFO Create() => new() { cbSize = Marshal.SizeOf<MONITORINFO>() };
}
