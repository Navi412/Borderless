namespace BorderlessTool.Win32Interop;

/// <summary>
/// Índices de nIndex para GetWindowLongPtr / SetWindowLongPtr.
/// </summary>
internal static class WindowLongIndex
{
    public const int GWL_STYLE = -16;   // estilo "normal" (WS_*)
    public const int GWL_EXSTYLE = -20; // estilo extendido (WS_EX_*)
}

/// <summary>
/// Subconjunto de bits de WS_STYLE relevantes para quitar el marco.
/// [Flags] porque en Win32 el estilo es una máscara de bits combinada con OR;
/// aquí los combinamos igual con | y los quitamos con &amp; ~flag.
/// </summary>
[Flags]
internal enum WindowStyles : long
{
    WS_BORDER     = 0x00800000L, // borde fino de 1px
    WS_DLGFRAME   = 0x00400000L, // borde de estilo diálogo (sin barra de título)
    WS_CAPTION    = 0x00C00000L, // = WS_BORDER | WS_DLGFRAME: la barra de título completa
    WS_THICKFRAME = 0x00040000L, // borde grueso redimensionable (con el que se arrastra para cambiar tamaño)
}

/// <summary>
/// Subconjunto de bits de WS_EX_* relevantes: los "biseles" 3D que Windows
/// dibuja alrededor de la ventana además del propio marco de WS_CAPTION.
/// </summary>
[Flags]
internal enum WindowStylesEx : long
{
    WS_EX_WINDOWEDGE = 0x00000100L, // borde elevado en el lado exterior
    WS_EX_CLIENTEDGE = 0x00000200L, // borde hundido en el lado del área cliente
}

/// <summary>
/// Flags de uFlags para SetWindowPos. Solo el subconjunto que usamos.
/// </summary>
internal static class SetWindowPosFlags
{
    public const uint SWP_NOZORDER     = 0x0004; // no tocar el orden Z (no la traigas al frente ni la mandes atrás)
    public const uint SWP_NOACTIVATE   = 0x0010; // no le des el foco al reposicionarla
    // Obligatorio tras cambiar GWL_STYLE/GWL_EXSTYLE: fuerza a Windows a
    // recalcular el frame no-cliente (WM_NCCALCSIZE) y repintarlo. Sin este
    // flag el cambio de estilo no se refleja hasta que algo más fuerza el redibujado.
    public const uint SWP_FRAMECHANGED = 0x0020;
}

/// <summary>
/// Flags de dwFlags para MonitorFromWindow.
/// </summary>
internal static class MonitorFlags
{
    // Si la ventana no intersecta ningún monitor, devuelve el más cercano
    // en vez de un handle nulo. Evita tener que comprobar null aparte.
    public const uint MONITOR_DEFAULTTONEAREST = 0x00000002;
}

/// <summary>
/// Valores de uCmd para GetWindow. Solo usamos GW_OWNER para filtrar
/// ventanas "propiedad de" otra ventana (tooltips, popups internos, etc.)
/// durante la enumeración.
/// </summary>
internal static class GetWindowCmd
{
    public const uint GW_OWNER = 4;
}
