using System.ComponentModel;

namespace inpsNuGet;

/// <summary>A hover/press/toggle-aware clickable row. Windows Forms only (net8.0-windows).</summary>
[ToolboxItem(true)]
public class ClickableElement : Panel
{
    static ClickableElementColors s_defaultColors = ClickableElementColors.Classic;

    readonly string _title;
    readonly Label _label;
    ClickableElementColors _colors = s_defaultColors;
    Action? _onClick;
    bool _hovered, _pressed, _toggled;

    /// <summary>The colours new elements start with. Apps can set this once (for example to match a theme).</summary>
    public static ClickableElementColors DefaultColors
    {
        get => s_defaultColors;
        set => s_defaultColors = value ?? ClickableElementColors.Classic;
    }

    public ClickableElement() : this("Title") { }

    public ClickableElement(string title)
    {
        _title = title;
        Height = 38;
        Width = 50;
        BorderStyle = BorderStyle.FixedSingle;
        Margin = new Padding(3, 3, 3, 0);
        Cursor = Cursors.Hand;

        _label = new Label
        {
            Text = string.IsNullOrEmpty(title) ? "Title" : title,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(3, 0, 3, 0),
            AutoEllipsis = true,
            Cursor = Cursors.Hand
        };
        Controls.Add(_label);

        // The row and its label both report the mouse, so hovering the border or the text behaves the same.
        foreach (Control c in new Control[] { this, _label })
        {
            c.MouseEnter += (_, _) => UpdateHover();
            c.MouseLeave += (_, _) => UpdateHover();
            c.MouseDown += OnItemMouseDown;
            c.MouseUp += OnItemMouseUp;
        }

        UpdateVisualState();
    }

    /// <summary>The colours of this element. Changing it repaints the element immediately.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ClickableElementColors Colors
    {
        get => _colors;
        set
        {
            _colors = value ?? ClickableElementColors.Classic;
            UpdateVisualState();
        }
    }

    public string Title => _title;

    public ClickableElement SetEvent(Action onClick) { _onClick = onClick; return this; }

    public ClickableElement Toggle()
    {
        _toggled = !_toggled;
        UpdateVisualState();
        return this;
    }

    public ClickableElement SetToggled(bool toggled)
    {
        if (_toggled != toggled)
        {
            Toggle();
        }
        return this;
    }

    public string GetTitle() => _title;
    public bool IsToggled() => _toggled;

    bool CursorInside() => IsHandleCreated && ClientRectangle.Contains(PointToClient(Cursor.Position));

    void UpdateHover()
    {
        _hovered = CursorInside();
        if (!_hovered)
        {
            _pressed = false;
        }
        UpdateVisualState();
    }

    void OnItemMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        _pressed = true;
        UpdateVisualState();
    }

    void OnItemMouseUp(object? sender, MouseEventArgs e)
    {
        bool wasPressed = _pressed;
        _pressed = false;
        UpdateVisualState();
        if (wasPressed && e.Button == MouseButtons.Left && CursorInside()) _onClick?.Invoke();
    }

    void UpdateVisualState()
    {
        ClickableElementColors c = _colors;
        Color back = (_toggled, _pressed, _hovered) switch
        {
            (true, true, _) => c.ToggledPressed,
            (true, _, true) => c.ToggledHover,
            (true, _, _) => c.Toggled,
            (false, true, _) => c.Pressed,
            (false, _, true) => c.Hover,
            _ => c.Normal
        };
        BackColor = back;
        _label.BackColor = back;
        _label.ForeColor = _toggled ? c.ToggledText : c.Text;
    }
}
