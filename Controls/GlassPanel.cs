using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>
/// 
/// </summary>
public class GlassPanel : Panel
{
    private bool _hovered;
    private bool _pressed;

    private Color _gradientStart = Color.FromArgb(95, 255, 255, 255);
    private Color _gradientEnd = Color.FromArgb(45, 165, 195, 220);
    private int _cornerRadius = 22;
    private int _glassOpacity = 75;
    private bool _useGradient = true;
    private float _gradientAngle = 90f;

    /// <summary>
    /// 
    /// </summary>
    public GlassPanel()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.Selectable |
            ControlStyles.StandardClick, true);

        Size = new Size(180, 56);
        BackColor = Color.Transparent;
        Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        Text = string.Empty;
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    /// <summary>
    /// 
    /// </summary>
    [Category("Glass Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color GradientStart
    {
        get => _gradientStart;
        set { _gradientStart = value; Invalidate(); }
    }

    /// <summary>
    /// 
    /// </summary>
    [Category("Glass Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color GradientEnd
    {
        get => _gradientEnd;
        set { _gradientEnd = value; Invalidate(); }
    }

    /// <summary>
    /// 
    /// </summary>
    [Category("Glass Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool UseGradient
    {
        get => _useGradient;
        set { _useGradient = value; Invalidate(); }
    }

    /// <summary>
    /// 
    /// </summary>
    [Category("Glass Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float GradientAngle
    {
        get => _gradientAngle;
        set { _gradientAngle = value; Invalidate(); }
    }

    /// <summary>
    /// 
    /// </summary>
    [Category("Glass Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int GlassOpacity
    {
        get => _glassOpacity;
        set
        {
            _glassOpacity = Math.Clamp(value, 0, 255);
            Invalidate();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [Category("Glass Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            _cornerRadius = Math.Max(0, value);
            Invalidate();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="e"></param>
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.CompositingQuality = CompositingQuality.HighQuality;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.TextContrast = 0;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.CompositingMode = CompositingMode.SourceOver;
        g.CompositingQuality = CompositingQuality.HighQuality;

        if (Width < 8 || Height < 8)
            return;

        var bounds = new RectangleF(
            3, 3, Width - 7, Height - 7);

        float radius = Math.Min(
            CornerRadius,
            Math.Min(bounds.Width, bounds.Height) / 2f);

        using var path = RoundedPath(bounds, radius);

        // 1. Glass body
        Color start = ApplyOpacity(GradientStart);
        Color end = ApplyOpacity(
            UseGradient ? GradientEnd : GradientStart);

        if (_hovered)
        {
            start = Brighten(start, 25);
            end = Brighten(end, 25);
        }

        if (!Enabled)
        {
            start = Color.FromArgb(45, Color.Gray);
            end = Color.FromArgb(30, Color.Gray);
        }

        using (var fill = new LinearGradientBrush(
            bounds, start, end, GradientAngle))
        {
            g.FillPath(fill, path);
        }

        // 2. Internal frosted sheen
        var inner = RectangleF.Inflate(bounds, -3, -3);
        using (var innerPath = RoundedPath(
            inner, Math.Max(0, radius - 3)))
        using (var sheen = new LinearGradientBrush(
            inner,
            Color.FromArgb(80, Color.White),
            Color.FromArgb(0, Color.White),
            90f))
        {
            g.FillPath(sheen, innerPath);
        }

        // 3. Top reflective highlight
        var highlight = new RectangleF(
            bounds.X + 8,
            bounds.Y + 5,
            bounds.Width - 16,
            Math.Max(1, bounds.Height * 0.42f));

        if (highlight.Width > 0)
        {
            using var highlightPath = RoundedPath(
                highlight, Math.Max(0, radius - 8));

            using var highlightBrush = new LinearGradientBrush(
                highlight,
                Color.FromArgb(105, Color.White),
                Color.FromArgb(0, Color.White),
                90f);

            g.FillPath(highlightBrush, highlightPath);
        }

        // 4. Thick glass edge
        using (var outerPen = new Pen(
            Color.FromArgb(185, Color.White), 2f))
        {
            g.DrawPath(outerPen, path);
        }

        using (var innerPen = new Pen(
            Color.FromArgb(90, 120, 155, 180), 1f))
        using (var innerPath = RoundedPath(
            RectangleF.Inflate(bounds, -2, -2),
            Math.Max(0, radius - 2)))
        {
            g.DrawPath(innerPen, innerPath);
        }

        // 5. Pressed-state overlay
        if (_pressed)
        {
            using var pressBrush =
                new SolidBrush(Color.FromArgb(55, Color.Black));

            g.FillPath(pressBrush, path);
        }

        // 7. Keyboard focus indicator
        if (Focused && ShowFocusCues)
        {
            var focusRect = Rectangle.Inflate(
                Rectangle.Round(bounds), -6, -6);

            ControlPaint.DrawFocusRectangle(g, focusRect);
        }
    }

    private Color ApplyOpacity(Color color)
    {
        int alpha = color.A * GlassOpacity / 255;
        return Color.FromArgb(alpha, color.R, color.G, color.B);
    }

    private static Color Brighten(Color color, int amount)
    {
        return Color.FromArgb(
            color.A,
            Math.Min(255, color.R + amount),
            Math.Min(255, color.G + amount),
            Math.Min(255, color.B + amount));
    }

    private static GraphicsPath RoundedPath(
        RectangleF rect, float radius)
    {
        var path = new GraphicsPath();

        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        float d = radius * 2f;

        path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();

        return path;
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hovered = true;
        Invalidate();
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hovered = false;
        _pressed = false;
        Invalidate();
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            _pressed = true;
            Focus();
            Invalidate();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _pressed = false;
        Invalidate();
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Space)
        {
            _pressed = true;
            Invalidate();
            e.Handled = true;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        if (e.KeyCode == Keys.Space)
        {
            bool wasPressed = _pressed;
            _pressed = false;
            Invalidate();

            if (wasPressed)
                OnClick(EventArgs.Empty);

            e.Handled = true;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        _pressed = false;
        Invalidate();
    }
}