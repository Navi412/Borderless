using BorderlessTool.Win32Interop;

namespace BorderlessTool.Core;

/// <summary>
/// Aplica y revierte el borderless sobre una <see cref="ManagedWindow"/>.
/// Es la única clase que decide QUÉ estilos quitar y a qué rectángulo mover
/// la ventana; NativeMethods solo sabe CÓMO llamar a Win32.
/// </summary>
internal static class BorderlessWindowService
{
    private const uint RepositionFlags =
        SetWindowPosFlags.SWP_NOZORDER | SetWindowPosFlags.SWP_NOACTIVATE | SetWindowPosFlags.SWP_FRAMECHANGED;

    public static void ApplyBorderless(ManagedWindow window)
    {
        if (window.IsBorderless)
            return; // ya aplicado: no pisar el snapshot con el estado ya modificado

        long style = NativeMethods.GetWindowLongPtr(window.Handle, WindowLongIndex.GWL_STYLE);
        long exStyle = NativeMethods.GetWindowLongPtr(window.Handle, WindowLongIndex.GWL_EXSTYLE);
        NativeMethods.GetWindowRect(window.Handle, out RECT originalRect);

        window.OriginalState = new WindowSnapshot(style, exStyle, originalRect);

        long newStyle = style & ~(long)(WindowStyles.WS_CAPTION | WindowStyles.WS_THICKFRAME | WindowStyles.WS_BORDER);
        long newExStyle = exStyle & ~(long)(WindowStylesEx.WS_EX_WINDOWEDGE | WindowStylesEx.WS_EX_CLIENTEDGE);

        NativeMethods.SetWindowLongPtr(window.Handle, WindowLongIndex.GWL_STYLE, (nint)newStyle);
        NativeMethods.SetWindowLongPtr(window.Handle, WindowLongIndex.GWL_EXSTYLE, (nint)newExStyle);

        RECT monitor = MonitorHelper.GetMonitorBounds(window.Handle);

        NativeMethods.SetWindowPos(
            window.Handle,
            0,
            monitor.Left, monitor.Top,
            monitor.Width, monitor.Height,
            RepositionFlags);
    }

    public static void Restore(ManagedWindow window)
    {
        if (window.OriginalState is not { } snapshot)
            return; // nunca se aplicó (o ya se revirtió): nada que hacer

        NativeMethods.SetWindowLongPtr(window.Handle, WindowLongIndex.GWL_STYLE, (nint)snapshot.Style);
        NativeMethods.SetWindowLongPtr(window.Handle, WindowLongIndex.GWL_EXSTYLE, (nint)snapshot.ExStyle);

        NativeMethods.SetWindowPos(
            window.Handle,
            0,
            snapshot.Rect.Left, snapshot.Rect.Top,
            snapshot.Rect.Width, snapshot.Rect.Height,
            RepositionFlags);

        window.OriginalState = null;
    }
}
