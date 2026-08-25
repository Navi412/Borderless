namespace BorderlessTool.UI;

/// <summary>
/// Fábrica de botones con el estilo del tema ya aplicado, para que MainForm
/// no repita la misma configuración de FlatStyle/colores en cada botón.
/// </summary>
internal static class ButtonFactory
{
    public static Button Create(string text, bool primary)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(14, 8, 14, 8),
            Margin = new Padding(6, 0, 0, 0),
            FlatStyle = FlatStyle.Flat,
            Font = Theme.FontBase,
            Cursor = Cursors.Hand,
            BackColor = primary ? Theme.Accent : Theme.SurfaceAlt,
            ForeColor = primary ? Theme.TextOnAccent : Theme.TextPrimary,
        };

        button.FlatAppearance.BorderSize = primary ? 0 : 1;
        button.FlatAppearance.BorderColor = Theme.Border;
        button.FlatAppearance.MouseOverBackColor = primary ? Theme.AccentHover : Theme.Border;

        return button;
    }
}
