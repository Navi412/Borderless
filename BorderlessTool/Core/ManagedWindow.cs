using BorderlessTool.Win32Interop;

namespace BorderlessTool.Core;

/// <summary>
/// Snapshot del estilo y posición originales de una ventana, tomado justo
/// antes de aplicarle el borderless. Es lo único que necesitamos guardar
/// para poder revertir con exactitud.
/// </summary>
internal readonly record struct WindowSnapshot(long Style, long ExStyle, RECT Rect);

/// <summary>
/// Representa una ventana top-level del sistema tal como la ve la UI:
/// handle nativo + metadatos + snapshot opcional si ya se le aplicó borderless.
/// </summary>
internal sealed class ManagedWindow
{
    public nint Handle { get; }
    public string Title { get; }
    public string ProcessName { get; }

    // null si nunca se aplicó borderless (o ya se revirtió).
    public WindowSnapshot? OriginalState { get; set; }

    public bool IsBorderless => OriginalState is not null;

    public ManagedWindow(nint handle, string title, string processName)
    {
        Handle = handle;
        Title = title;
        ProcessName = processName;
    }

    public override string ToString() => $"{ProcessName} — {Title}";
}
