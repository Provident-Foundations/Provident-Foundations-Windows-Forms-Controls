using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>
/// A Windows Forms button drawn as a piece of glass: rounded corners, a soft layered shadow,
/// a configurable two-color gradient body, a glossy upper pane, a bottom bounce light and a rim light.
/// </summary>
/// <remarks>
/// <para>
/// The control inherits <see cref="Button"/>, so <see cref="Control.Click"/>, <c>DialogResult</c>,
/// keyboard activation (Space / Enter), mnemonics and focus handling keep working.
/// </para>
/// <para>
/// The background is painted by the control itself. Leave <see cref="Control.BackColor"/> transparent
/// (the default) to let the parent's background show around the rounded corners and through any
/// translucent gradient colors, or set a solid color that matches the surrounding surface.
/// </para>
/// </remarks>
[ToolboxItem(true)]
[DefaultEvent(nameof(Click))]
[DefaultProperty(nameof(Text))]
[DesignerCategory("Code")]
[Description("A rounded glass-style button with configurable gradient colors, a glossy highlight and a soft shadow.")]
public class GlassButton : Button
{
    private static readonly Color DisabledTint = Color.FromArgb(176, 184, 198);

    private int _cornerRadius = 16;
    private Color _gradientColor1 = Color.FromArgb(56, 189, 248);
    private Color _gradientColor2 = Color.FromArgb(37, 99, 235);
    private float _gradientAngle = 90f;
    private Color _glassHighlightColor = Color.White;
    private int _glassHighlightStrength = 120;
    private Color _shadowColor = Color.Black;
    private int _shadowOpacity = 90;
    private int _shadowSize = 7;
    private int _shadowOffsetY = 3;
    private int _pressDepth = 2;

    private bool _hovered;
    private bool _mousePressed;
    private bool _keyPressed;

    /// <summary>
    /// Initializes a new instance of the <see cref="GlassButton"/> class.
    /// </summary>
    public GlassButton()
    {
        SetStyle(
            ControlStyles.UserPaint
            | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor,
            true);

        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;
    }

    /// <summary>
    /// The default size of a new <see cref="GlassButton"/>.
    /// </summary>
    protected override Size DefaultSize => new(180, 48);

    #region Appearance properties

    /// <summary>
    /// Gets or sets the corner radius of the button face in pixels. Zero draws square corners;
    /// use half of the button height for a pill shape.
    /// </summary>
    [Category("Glass Appearance")]
    [DefaultValue(16)]
    [Description("Corner radius of the button face in pixels. Use half the button height for a pill shape.")]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            _cornerRadius = Math.Clamp(value, 0, 200);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the first color of the body gradient. The color may include transparency.
    /// </summary>
    [Category("Glass Appearance")]
    [DefaultValue(typeof(Color), "56, 189, 248")]
    [Description("First color of the body gradient. Include an alpha value for translucent glass.")]
    public Color GradientColor1
    {
        get => _gradientColor1;
        set
        {
            _gradientColor1 = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the second color of the body gradient. The color may include transparency.
    /// </summary>
    [Category("Glass Appearance")]
    [DefaultValue(typeof(Color), "37, 99, 235")]
    [Description("Second color of the body gradient. Include an alpha value for translucent glass.")]
    public Color GradientColor2
    {
        get => _gradientColor2;
        set
        {
            _gradientColor2 = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the direction of the body gradient in degrees: 0 is left to right,
    /// 90 is top to bottom and 45 is a diagonal from top-left to bottom-right.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The angle is not finite.</exception>
    [Category("Glass Appearance")]
    [DefaultValue(90f)]
    [Description("Direction of the body gradient in degrees: 0 is left to right, 90 is top to bottom.")]
    public float GradientAngle
    {
        get => _gradientAngle;
        set
        {
            if (!float.IsFinite(value))
                throw new ArgumentOutOfRangeException(nameof(value), "The gradient angle must be finite.");

            _gradientAngle = value % 360f;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the color of the glossy highlight, the bottom bounce light and the rim light.
    /// White works best on most gradients.
    /// </summary>
    [Category("Glass Appearance")]
    [DefaultValue(typeof(Color), "White")]
    [Description("Color of the glossy highlight, bounce light and rim light.")]
    public Color GlassHighlightColor
    {
        get => _glassHighlightColor;
        set
        {
            _glassHighlightColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets how strong the glossy highlight is, from 0 (no glass overlay) to 255 (strongest).
    /// </summary>
    [Category("Glass Appearance")]
    [DefaultValue(120)]
    [Description("Strength of the glossy highlight, from 0 (flat gradient) to 255 (strongest).")]
    public int GlassHighlightStrength
    {
        get => _glassHighlightStrength;
        set
        {
            _glassHighlightStrength = Math.Clamp(value, 0, 255);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the downward travel of the button face when it is pressed, in pixels.
    /// </summary>
    [Category("Glass Appearance")]
    [DefaultValue(2)]
    [Description("Downward travel of the button face while pressed, in pixels. Set to 0 to disable.")]
    public int PressDepth
    {
        get => _pressDepth;
        set
        {
            _pressDepth = Math.Clamp(value, 0, 8);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the color of the soft shadow drawn underneath the button.
    /// </summary>
    [Category("Glass Shadow")]
    [DefaultValue(typeof(Color), "Black")]
    [Description("Color of the soft shadow underneath the button.")]
    public Color ShadowColor
    {
        get => _shadowColor;
        set
        {
            _shadowColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets how dark the shadow appears, from 0 (no shadow) to 255 (darkest).
    /// The value is the approximate opacity right next to the button.
    /// </summary>
    [Category("Glass Shadow")]
    [DefaultValue(90)]
    [Description("Approximate opacity of the shadow next to the button, from 0 (none) to 255 (darkest).")]
    public int ShadowOpacity
    {
        get => _shadowOpacity;
        set
        {
            _shadowOpacity = Math.Clamp(value, 0, 255);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets how far the shadow spreads beyond the button face, in pixels.
    /// Space for the shadow is reserved inside the control bounds.
    /// </summary>
    [Category("Glass Shadow")]
    [DefaultValue(7)]
    [Description("How far the shadow spreads beyond the button face, in pixels. Zero disables the shadow.")]
    public int ShadowSize
    {
        get => _shadowSize;
        set
        {
            _shadowSize = Math.Clamp(value, 0, 40);
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the vertical offset of the shadow in pixels. Positive values move the shadow down,
    /// negative values move it up.
    /// </summary>
    [Category("Glass Shadow")]
    [DefaultValue(3)]
    [Description("Vertical offset of the shadow in pixels. Positive values move the shadow down.")]
    public int ShadowOffsetY
    {
        get => _shadowOffsetY;
        set
        {
            _shadowOffsetY = Math.Clamp(value, -20, 20);
            Invalidate();
        }
    }

    #endregion

    private bool IsPressed => Enabled && (_mousePressed || _keyPressed);

    #region Painting

    /// <summary>Paints the background without changing the graphics state for the glass face.</summary>
    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
        GraphicsState state = pevent.Graphics.Save();
        try
        {
            base.OnPaintBackground(pevent);
        }
        finally
        {
            pevent.Graphics.Restore(state);
        }
    }

    /// <summary>
    /// Paints the shadow, glass face, focus ring and caption over the control background.
    /// </summary>
    protected override void OnPaint(PaintEventArgs pevent)
    {
        OnPaintBackground(pevent);
        Graphics g = pevent.Graphics;
        GraphicsState state = g.Save();
        try
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;

            int spread = _shadowSize;
            int offsetY = spread == 0 ? 0 : _shadowOffsetY;
            int pressDepth = _pressDepth;

            // Reserve room inside the control for the shadow spread, its vertical offset and the press travel.
            int insetLeft = spread;
            int insetRight = spread;
            int insetTop = Math.Max(0, spread - offsetY);
            int insetBottom = Math.Max(0, spread + offsetY + pressDepth);

            var baseFace = Rectangle.FromLTRB(insetLeft, insetTop, Width - insetRight, Height - insetBottom);
            if (baseFace.Width <= 0 || baseFace.Height <= 0)
            {
                return;
            }

            bool enabled = Enabled;
            bool pressed = IsPressed;
            int shift = pressed ? Math.Min(pressDepth, baseFace.Height / 4) : 0;

            var face = baseFace;
            face.Offset(0, shift);

            (Color first, Color second) = ResolveGradientColors(enabled, pressed);
            float radius = Math.Min(_cornerRadius, Math.Min(face.Width, face.Height) / 2f);

            DrawShadow(g, baseFace, radius, spread, offsetY, pressed);
            DrawGlassFace(g, face, radius, first, second, enabled, pressed);
            DrawFocusRing(g, face, radius);
            DrawCaption(g, face, enabled, pressed);
        }
        finally
        {
            g.Restore(state);
        }
    }

    private (Color First, Color Second) ResolveGradientColors(bool enabled, bool pressed)
    {
        if (!enabled)
        {
            return (BlendColor(_gradientColor1, DisabledTint, 0.6f), BlendColor(_gradientColor2, DisabledTint, 0.6f));
        }

        if (pressed)
        {
            return (DarkenColor(_gradientColor1, 0.14f), DarkenColor(_gradientColor2, 0.10f));
        }

        if (_hovered)
        {
            return (LightenColor(_gradientColor1, 0.10f), LightenColor(_gradientColor2, 0.08f));
        }

        return (_gradientColor1, _gradientColor2);
    }

    /// <summary>
    /// Draws the soft shadow as stacked rounded layers: each layer spreads further and is more transparent,
    /// which approximates a blur without needing an external image.
    /// </summary>
    private void DrawShadow(Graphics g, Rectangle baseFace, float radius, int spread, int offsetY, bool pressed)
    {
        if (spread <= 0 || _shadowOpacity <= 0)
        {
            return;
        }

        int layers = Math.Clamp(spread, 1, 14);
        float pressedScale = pressed ? 0.8f : 1f;

        for (int layer = layers; layer >= 1; layer--)
        {
            float fade = 1f - ((float)(layer - 1) / layers); // 1 at the innermost layer, small at the outermost
            float expand = spread * ((float)layer / layers);
            float alpha = Math.Clamp((3f * _shadowOpacity * fade * fade * pressedScale) / layers, 0f, 255f);
            int alphaByte = (int)Math.Round(alpha);
            if (alphaByte <= 0)
            {
                continue;
            }

            var rect = new RectangleF(
                baseFace.X - expand,
                baseFace.Y + offsetY - expand,
                baseFace.Width + (2f * expand),
                baseFace.Height + (2f * expand));

            using GraphicsPath shadowPath = CreateRoundedRectangle(rect, radius + expand);
            using var shadowBrush = new SolidBrush(Color.FromArgb(alphaByte, _shadowColor));
            g.FillPath(shadowBrush, shadowPath);
        }
    }

    /// <summary>
    /// Draws the gradient body, the glass highlight panes, the inner bottom shade and the rim light.
    /// </summary>
    private void DrawGlassFace(Graphics g, Rectangle face, float radius, Color color1, Color color2, bool enabled, bool pressed)
    {
        using GraphicsPath facePath = CreateRoundedRectangle(face, radius);

        // 1. Body gradient.
        using (var body = new LinearGradientBrush(face, color1, color2, _gradientAngle))
        {
            body.WrapMode = WrapMode.TileFlipXY;
            g.FillPath(body, facePath);
        }

        int highlight = enabled ? _glassHighlightStrength : (int)(_glassHighlightStrength * 0.35f);

        // 2. Glass overlays, clipped to the rounded face.
        GraphicsState state = g.Save();
        try
        {
            g.SetClip(facePath, CombineMode.Intersect);

            if (highlight > 0)
            {
                // Glossy upper pane: bright at the top edge, fading to clear around the middle.
                float glossHeight = Math.Max(2f, face.Height * 0.55f);
                var glossRect = new RectangleF(face.X, face.Y, face.Width, glossHeight);
                using var gloss = new LinearGradientBrush(
                    glossRect,
                    Color.FromArgb(highlight, _glassHighlightColor),
                    Color.FromArgb(0, _glassHighlightColor),
                    90f);
                gloss.InterpolationColors = new ColorBlend
                {
                    Colors =
                    [
                        Color.FromArgb(highlight, _glassHighlightColor),
                        Color.FromArgb((int)(highlight * 0.50f), _glassHighlightColor),
                        Color.FromArgb((int)(highlight * 0.10f), _glassHighlightColor),
                        Color.FromArgb(0, _glassHighlightColor),
                    ],
                    Positions = [0f, 0.32f, 0.80f, 1f],
                };
                g.FillRectangle(gloss, glossRect);

                // Light bouncing up from the bottom edge.
                float bounceHeight = Math.Max(2f, face.Height * 0.34f);
                var bounceRect = new RectangleF(face.X, face.Bottom - bounceHeight, face.Width, bounceHeight);
                using var bounce = new LinearGradientBrush(
                    bounceRect,
                    Color.FromArgb(0, _glassHighlightColor),
                    Color.FromArgb((int)(highlight * 0.30f), _glassHighlightColor),
                    90f);
                g.FillRectangle(bounce, bounceRect);
            }

            // A soft dark strip just inside the lower rim gives the glass some visible thickness.
            if (enabled && face.Width > 2 && face.Height > 2)
            {
                var innerRect = new RectangleF(face.X + 1f, face.Y + 1f, face.Width - 2f, face.Height - 2f);
                using GraphicsPath innerPath = CreateRoundedRectangle(innerRect, Math.Max(0f, radius - 1f));
                using var bottomShade = new LinearGradientBrush(
                    innerRect,
                    Color.FromArgb(0, 0, 0, 0),
                    Color.FromArgb(pressed ? 55 : 38, DarkenColor(color2, 0.7f)),
                    90f);
                using var shadePen = new Pen(bottomShade, 2.2f);
                g.DrawPath(shadePen, innerPath);
            }
        }
        finally
        {
            g.Restore(state);
        }

        // 3. Rim light: bright along the top edge, fading toward the bottom.
        Color rimTop = Color.FromArgb(enabled ? 215 : 100, _glassHighlightColor);
        Color rimBottom = Color.FromArgb(enabled ? 70 : 35, _glassHighlightColor);
        using var rimBrush = new LinearGradientBrush(face, rimTop, rimBottom, 90f);
        using var rimPen = new Pen(rimBrush, 1.15f);
        g.DrawPath(rimPen, facePath);
    }

    private void DrawFocusRing(Graphics g, Rectangle face, float radius)
    {
        if (!Focused || !ShowFocusCues)
        {
            return;
        }

        var ringRect = new RectangleF(face.X - 1.5f, face.Y - 1.5f, face.Width + 3f, face.Height + 3f);
        using GraphicsPath ringPath = CreateRoundedRectangle(ringRect, radius + 1.5f);
        Color ringColor = BlendColor(_glassHighlightColor, _gradientColor2, 0.35f);
        using var ringPen = new Pen(Color.FromArgb(220, ringColor), 1.5f);
        g.DrawPath(ringPen, ringPath);
    }

    private void DrawCaption(Graphics g, Rectangle face, bool enabled, bool pressed)
    {
        if (string.IsNullOrEmpty(Text))
        {
            return;
        }

        Rectangle textRect = Rectangle.FromLTRB(
            face.Left + Padding.Left, face.Top + Padding.Top,
            face.Right - Padding.Right, face.Bottom - Padding.Bottom);
        if (textRect.Width <= 0 || textRect.Height <= 0)
        {
            return;
        }

        Color captionColor = enabled
            ? (pressed ? BlendColor(ForeColor, Color.Black, 0.12f) : ForeColor)
            : BlendColor(ForeColor, Color.FromArgb(228, 232, 240), 0.55f);

        TextFormatFlags flags =
            TextFormatFlags.HorizontalCenter
            | TextFormatFlags.VerticalCenter
            | TextFormatFlags.SingleLine
            | TextFormatFlags.EndEllipsis;

        if (!UseMnemonic)
        {
            flags |= TextFormatFlags.NoPrefix;
        }

        TextRenderer.DrawText(g, Text, Font, textRect, captionColor, flags);
    }

    /// <summary>
    /// Creates a closed path for a rectangle with rounded corners. The radius is clamped to half of the
    /// smaller side, so a radius of half the height produces a pill shape.
    /// </summary>
    private static GraphicsPath CreateRoundedRectangle(RectangleF rect, float radius)
    {
        var path = new GraphicsPath();

        if (rect.Width <= 0f || rect.Height <= 0f)
        {
            path.AddRectangle(rect);
            return path;
        }

        float clamped = Math.Min(Math.Max(0f, radius), Math.Min(rect.Width, rect.Height) / 2f);
        if (clamped <= 0.01f)
        {
            path.AddRectangle(rect);
            path.CloseFigure();
            return path;
        }

        float diameter = clamped * 2f;
        var arc = new RectangleF(rect.X, rect.Y, diameter, diameter);

        path.AddArc(arc, 180f, 90f);            // top-left
        arc.X = rect.Right - diameter;
        path.AddArc(arc, 270f, 90f);            // top-right
        arc.Y = rect.Bottom - diameter;
        path.AddArc(arc, 0f, 90f);              // bottom-right
        arc.X = rect.X;
        path.AddArc(arc, 90f, 90f);             // bottom-left

        path.CloseFigure();
        return path;
    }

    private static Color BlendColor(Color from, Color to, float amount)
    {
        amount = Math.Clamp(amount, 0f, 1f);
        return Color.FromArgb(
            Mix(from.A, to.A, amount),
            Mix(from.R, to.R, amount),
            Mix(from.G, to.G, amount),
            Mix(from.B, to.B, amount));

        static int Mix(int start, int end, float fraction) =>
            (int)Math.Round(start + ((end - start) * fraction), MidpointRounding.AwayFromZero);
    }

    private static Color LightenColor(Color color, float amount) =>
        BlendColor(color, Color.FromArgb(color.A, 255, 255, 255), amount);

    private static Color DarkenColor(Color color, float amount) =>
        BlendColor(color, Color.FromArgb(color.A, 0, 0, 0), amount);

    #endregion

    #region Interaction and invalidation

    /// <summary>Marks the hover state and repaints.</summary>
    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    /// <summary>Clears the hover and pressed states and repaints.</summary>
    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        _mousePressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    /// <summary>Marks the pressed state for the left mouse button and repaints.</summary>
    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left)
        {
            _mousePressed = true;
            Invalidate();
        }

        base.OnMouseDown(mevent);
    }

    /// <summary>Clears the pressed state for the left mouse button and repaints.</summary>
    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left)
        {
            _mousePressed = false;
            Invalidate();
        }

        base.OnMouseUp(mevent);
    }

    /// <summary>Clears the pressed state when mouse capture is lost.</summary>
    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        if (!Capture)
        {
            _mousePressed = false;
            Invalidate();
        }

        base.OnMouseCaptureChanged(e);
    }

    /// <summary>Shows the pressed state while Space or Enter is held on the focused button.</summary>
    protected override void OnKeyDown(KeyEventArgs kevent)
    {
        if (!_keyPressed && kevent.KeyCode is Keys.Space or Keys.Enter)
        {
            _keyPressed = true;
            Invalidate();
        }

        base.OnKeyDown(kevent);
    }

    /// <summary>Clears the keyboard pressed state and repaints.</summary>
    protected override void OnKeyUp(KeyEventArgs kevent)
    {
        if (_keyPressed && kevent.KeyCode is Keys.Space or Keys.Enter)
        {
            _keyPressed = false;
            Invalidate();
        }

        base.OnKeyUp(kevent);
    }

    /// <summary>Clears transient states when the button loses focus.</summary>
    protected override void OnLostFocus(EventArgs e)
    {
        _keyPressed = false;
        _mousePressed = false;
        Invalidate();
        base.OnLostFocus(e);
    }

    /// <summary>Draws the focus ring when the button receives focus.</summary>
    protected override void OnGotFocus(EventArgs e)
    {
        Invalidate();
        base.OnGotFocus(e);
    }

    /// <summary>Clears transient states when the button is enabled or disabled.</summary>
    protected override void OnEnabledChanged(EventArgs e)
    {
        _hovered = false;
        _mousePressed = false;
        _keyPressed = false;
        Invalidate();
        base.OnEnabledChanged(e);
    }

    /// <summary>Repaints when the text changes.</summary>
    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }

    /// <summary>Repaints when the font changes.</summary>
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        Invalidate();
    }

    /// <summary>Repaints when the text color changes.</summary>
    protected override void OnForeColorChanged(EventArgs e)
    {
        base.OnForeColorChanged(e);
        Invalidate();
    }

    /// <summary>Repaints when the background color changes.</summary>
    protected override void OnBackColorChanged(EventArgs e)
    {
        base.OnBackColorChanged(e);
        Invalidate();
    }

    /// <summary>Repaints when the parent's background color changes, which matters for a transparent background.</summary>
    protected override void OnParentBackColorChanged(EventArgs e)
    {
        base.OnParentBackColorChanged(e);
        Invalidate();
    }

    /// <summary>Repaints when the padding changes, since it affects the caption rectangle.</summary>
    protected override void OnPaddingChanged(EventArgs e)
    {
        base.OnPaddingChanged(e);
        Invalidate();
    }

    #endregion
}