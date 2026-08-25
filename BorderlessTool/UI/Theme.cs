namespace BorderlessTool.UI;

/// <summary>
/// Paleta y fuentes centralizadas del tema oscuro minimalista. Vive aparte
/// de MainForm para no mezclar "qué colores usamos" con "cómo se maqueta la
/// ventana".
/// </summary>
internal static class Theme
{
    public static readonly Color Background = ColorTranslator.FromHtml("#1B1B22");
    public static readonly Color Surface = ColorTranslator.FromHtml("#24242E");
    public static readonly Color SurfaceAlt = ColorTranslator.FromHtml("#2B2B37");
    public static readonly Color Border = ColorTranslator.FromHtml("#38384A");

    public static readonly Color Accent = ColorTranslator.FromHtml("#6C4CE0");
    public static readonly Color AccentHover = ColorTranslator.FromHtml("#7D5FE8");

    public static readonly Color TextPrimary = ColorTranslator.FromHtml("#EDEDF2");
    public static readonly Color TextSecondary = ColorTranslator.FromHtml("#9B9BAA");
    public static readonly Color TextOnAccent = Color.White;

    public static readonly Color StateActive = ColorTranslator.FromHtml("#4CD97B");

    public static readonly Font FontBase = new("Segoe UI", 9.5f);
    public static readonly Font FontTitle = new("Segoe UI Semibold", 14f);
    public static readonly Font FontSmall = new("Segoe UI", 8.5f);
}
