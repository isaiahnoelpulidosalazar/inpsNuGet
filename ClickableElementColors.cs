namespace inpsNuGet;

/// <summary>The colours a <see cref="ClickableElement"/> uses for each of its visual states.</summary>
public sealed record ClickableElementColors(
    Color Normal,
    Color Hover,
    Color Pressed,
    Color Toggled,
    Color ToggledHover,
    Color ToggledPressed,
    Color Text,
    Color ToggledText)
{
    /// <summary>The original look (system grey rows, green when toggled).</summary>
    public static ClickableElementColors Classic { get; } = new(
        SystemColors.Control,
        Color.LightGray,
        Color.FromArgb(175, 175, 175),
        Color.FromArgb(58, 204, 0),
        Color.FromArgb(53, 189, 0),
        Color.FromArgb(48, 168, 0),
        SystemColors.ControlText,
        SystemColors.ControlText);
}
