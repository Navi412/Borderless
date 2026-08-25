using System.Runtime.InteropServices;
using System.Text;

namespace BorderlessTool.Win32Interop;

/// <summary>
/// Wrapper fino sobre user32.dll. Solo firmas P/Invoke y su marshaling:
/// ninguna decisión de negocio vive aquí (eso es responsabilidad de Core).
/// </summary>
internal static class NativeMethods
{
    // Callback que EnumWindows invoca una vez por cada ventana top-level.
    // Devolver false corta la enumeración antes de tiempo; devolver true
    // continúa con la siguiente ventana.
    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    // Recorre todas las ventanas top-level del escritorio (no solo las
    // nuestras) invocando lpEnumFunc por cada una. lParam es un puntero
    // "de paso libre" que Win32 no toca: lo usamos para pasar contexto
    // gestionado (p. ej. un GCHandle) al callback sin estáticos.
    [DllImport("user32.dll")]
    public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    // True si la ventana está marcada visible (WS_VISIBLE). No implica que
    // esté en primer plano ni sin minimizar.
    [DllImport("user32.dll")]
    public static extern bool IsWindowVisible(IntPtr hWnd);

    // True si la ventana está minimizada.
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool IsIconic(IntPtr hWnd);

    // Longitud del título en caracteres, sin el terminador nulo. Se usa para
    // dimensionar el StringBuilder antes de llamar a GetWindowText.
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int GetWindowTextLength(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    // PID del proceso dueño de la ventana (lo necesitamos para el nombre de
    // proceso a mostrar en la lista). El valor de retorno es el thread ID,
    // que no usamos.
    [DllImport("user32.dll")]
    public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    // Con GW_OWNER devuelve el handle de la ventana "dueña" de hWnd, o
    // IntPtr.Zero si no tiene. Sirve para descartar de la lista ventanas
    // que son propiedad de otra (diálogos internos, tooltips) y quedarnos
    // solo con ventanas top-level "reales".
    [DllImport("user32.dll")]
    public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

    // GetWindowLongPtr/SetWindowLongPtr (con el sufijo *Ptr) existen como
    // exports reales de user32.dll tanto en procesos de 32 como de 64 bits
    // desde Windows 2000; a diferencia del código C/C++, en .NET no hace
    // falta el típico shim "if IntPtr.Size == 8 usa *Ptr, si no usa la
    // versión sin Ptr". Podemos llamarlas directamente siempre.
    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    // Rectángulo de la ventana en coordenadas de pantalla (incluye el marco
    // no-cliente). Con la app declarada Per-Monitor V2 en el manifest, estas
    // coordenadas son las reales, no las virtualizadas por DPI.
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    // Mueve/redimensiona la ventana y, con SWP_FRAMECHANGED, la obliga a
    // recalcular su frame no-cliente tras un cambio de estilo.
    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetWindowPos(
        IntPtr hWnd,
        IntPtr hWndInsertAfter,
        int x,
        int y,
        int cx,
        int cy,
        uint uFlags);

    // Handle del monitor sobre el que cae (mayoritariamente) la ventana.
    [DllImport("user32.dll")]
    public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    // Rellena lpmi.rcMonitor/rcWork para el monitor indicado. lpmi.cbSize
    // debe fijarse antes de llamar (ver MONITORINFO.Create()).
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);
}
