using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>
/// Provides a panel control that is painted with a configurable glass appearance.
/// </summary>
/// <seealso cref="Panel" />
[ToolboxItem(true)]
[DefaultProperty(nameof(Text))]
[DesignerCategory("Code")]
[Description("Provides a glass-style panel for grouping and arranging controls.")]
public class GlassPanel : Panel
{
    #region Private Member Declarations
    /// <summary>
    /// The color at the start of the panel gradient.
    /// </summary>
    private Color _gradientStart = Color.FromArgb(95, 255, 255, 255);

    /// <summary>
    /// The color at the end of the panel gradient.
    /// </summary>
    private Color _gradientEnd = Color.FromArgb(45, 165, 195, 220);

    /// <summary>
    /// The radius of the rounded panel corners.
    /// </summary>
    private int _cornerRadius = 22;

    /// <summary>
    /// The opacity of the glass gradient.
    /// </summary>
    private int _glassOpacity = 75;

    /// <summary>
    /// A value indicating whether the panel uses a two-color gradient.
    /// </summary>
    private bool _useGradient = true;

    /// <summary>
    /// The direction of the panel gradient in degrees.
    /// </summary>
    private float _gradientAngle = 90f;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="GlassPanel"/> class.
    /// </summary>
    public GlassPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint, true);
        SetStyle(ControlStyles.ContainerControl, true);
        SetStyle(ControlStyles.DoubleBuffer, true);
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        SetStyle(ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        SetStyle(ControlStyles.UserPaint, true);

        BackColor = Color.Transparent;
        Cursor = Cursors.Default;
        TabStop = false;
    }

    /// <summary>
    /// Gets the default size of a new <see cref="GlassPanel"/>.
    /// </summary>
    protected override Size DefaultSize => new(180, 56);
    #endregion

    #region Public Properties

    /// <summary>
    /// Gets or sets the color at the start of the panel gradient.
    /// </summary>
    /// <value>
    /// A <see cref="Color"/> value that is used at the start of the gradient.
    /// </value>
    [Category("Glass Appearance")]
    [DefaultValue(typeof(Color), "95, 255, 255, 255")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Description("The color at the start of the glass panel gradient.")]
    [Browsable(true)]
    public Color GradientStart
    {
        get => _gradientStart;
        set
        {
            if (_gradientStart == value)
            {
                return;
            }

            _gradientStart = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the color at the end of the panel gradient.
    /// </summary>
    /// <value>
    /// A <see cref="Color"/> value that is used at the end of the gradient.
    /// </value>
    [Category("Glass Appearance")]
    [DefaultValue(typeof(Color), "45, 165, 195, 220")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Description("The color at the end of the glass panel gradient.")]
    [Browsable(true)]
    public Color GradientEnd
    {
        get => _gradientEnd;
        set
        {
            if (_gradientEnd == value)
            {
                return;
            }

            _gradientEnd = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the panel uses a two-color gradient.
    /// </summary>
    /// <value>
    /// <b>true</b> to use <see cref="GradientStart"/> and <see cref="GradientEnd"/>;
    /// otherwise, <b>false</b> to use <see cref="GradientStart"/> for the entire panel.
    /// </value>
    [Category("Glass Appearance")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Description("Indicates whether the panel uses a two-color gradient.")]
    [Browsable(true)]
    public bool UseGradient
    {
        get => _useGradient;
        set
        {
            if (_useGradient == value)
            {
                return;
            }

            _useGradient = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the direction of the panel gradient in degrees.
    /// </summary>
    /// <value>
    /// A finite angle from 0 degrees, which is left to right, to 360 degrees.
    /// </value>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The value is not a finite number.
    /// </exception>
    [Category("Glass Appearance")]
    [DefaultValue(90f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Description("The direction of the glass panel gradient in degrees.")]
    [Browsable(true)]
    public float GradientAngle
    {
        get => _gradientAngle;
        set
        {
            if (!float.IsFinite(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), "The gradient angle must be finite.");
            }

            float angle = value % 360f;
            if (_gradientAngle == angle)
            {
                return;
            }

            _gradientAngle = angle;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the opacity of the glass gradient.
    /// </summary>
    /// <value>
    /// An integer from 0 to 255. The default is 75.
    /// </value>
    [Category("Glass Appearance")]
    [DefaultValue(75)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Description("The opacity of the glass panel gradient, from 0 to 255.")]
    [Browsable(true)]
    public int GlassOpacity
    {
        get => _glassOpacity;
        set
        {
            int opacity = System.Math.Clamp(value, 0, 255);
            if (_glassOpacity == opacity)
            {
                return;
            }

            _glassOpacity = opacity;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the radius of the panel corners.
    /// </summary>
    /// <value>
    /// An integer specifying the corner radius in pixels. A value of 0 draws square corners.
    /// </value>
    [Category("Glass Appearance")]
    [DefaultValue(22)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Description("The radius of the glass panel corners in pixels.")]
    [Browsable(true)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            int radius = Math.Max(0, value);
            if (_cornerRadius == radius)
            {
                return;
            }

            _cornerRadius = radius;
            Invalidate();
        }
    }
    #endregion

    #region Protected Method Overrides
    /// <summary>
    /// Paints the background of the panel.
    /// </summary>
    /// <param name="e">
    /// A <see cref="PaintEventArgs"/> that contains the event data.
    /// </param>
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);

        if (ClientRectangle.Width <= 0 || ClientRectangle.Height <= 0)
        {
            
            return;
        }

        if (GradientStart.A < 255 || (UseGradient && GradientEnd.A < 255))
        {
            GraphicsState state = e.Graphics.Save();
            try
            {
                base.OnPaintBackground(e);
            }
            finally
            {
                e.Graphics.Restore(state);
            }
        }

        Graphics g = e.Graphics;
        SmoothingMode smoothingMode = g.SmoothingMode;
        PixelOffsetMode pixelOffsetMode = g.PixelOffsetMode;
        CompositingMode compositingMode = g.CompositingMode;
        CompositingQuality compositingQuality = g.CompositingQuality;

        try
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingMode = CompositingMode.SourceOver;
            g.CompositingQuality = CompositingQuality.HighQuality;

            Rectangle bounds = ClientRectangle;
            if (bounds.Width < 8 || bounds.Height < 8)
            {
                using var fallbackBrush = new SolidBrush(ApplyOpacity(GradientStart));
                g.FillRectangle(fallbackBrush, bounds);
                return;
            }

            var glassBounds = new RectangleF(
                bounds.X + 3,
                bounds.Y + 3,
                bounds.Width - 7,
                bounds.Height - 7);

            float radius = Math.Min(
                CornerRadius,
                Math.Min(glassBounds.Width, glassBounds.Height) / 2f);

            using var path = RoundedPath(glassBounds, radius);
            Color start = ApplyOpacity(GradientStart);
            Color end = ApplyOpacity(UseGradient ? GradientEnd : GradientStart);

            using (var fill = new LinearGradientBrush(glassBounds, start, end, GradientAngle))
            {
                g.FillPath(fill, path);
            }

            var inner = RectangleF.Inflate(glassBounds, -3, -3);
            using (var innerPath = RoundedPath(inner, Math.Max(0, radius - 3)))
            using (var sheen = new LinearGradientBrush(
                inner,
                Color.FromArgb(80, Color.White),
                Color.FromArgb(0, Color.White),
                90f))
            {
                g.FillPath(sheen, innerPath);
            }

            var highlight = new RectangleF(
                glassBounds.X + 8,
                glassBounds.Y + 5,
                glassBounds.Width - 16,
                Math.Max(1, glassBounds.Height * 0.42f));

            if (highlight.Width > 0)
            {
                using var highlightPath = RoundedPath(highlight, Math.Max(0, radius - 8));
                using var highlightBrush = new LinearGradientBrush(
                    highlight,
                    Color.FromArgb(105, Color.White),
                    Color.FromArgb(0, Color.White),
                    90f);

                g.FillPath(highlightBrush, highlightPath);
            }

            using (var outerPen = new Pen(Color.FromArgb(185, Color.White), 2f))
            {
                g.DrawPath(outerPen, path);
            }

            using (var innerPen = new Pen(Color.FromArgb(90, 120, 155, 180), 1f))
            using (var innerPath = RoundedPath(
                RectangleF.Inflate(glassBounds, -2, -2),
                Math.Max(0, radius - 2)))
            {
                g.DrawPath(innerPen, innerPath);
            }
        }
        finally
        {
            g.SmoothingMode = smoothingMode;
            g.PixelOffsetMode = pixelOffsetMode;
            g.CompositingMode = compositingMode;
            g.CompositingQuality = compositingQuality;
        }
    }
    #endregion

    #region Private Methods / Functions

    /// <summary>
    /// Applies the configured glass opacity to a color.
    /// </summary>
    /// <param name="color">The source color.</param>
    /// <returns>The source color with the configured opacity applied.</returns>
    private Color ApplyOpacity(Color color)
    {
        int alpha = color.A * GlassOpacity / 255;
        return Color.FromArgb(alpha, color.R, color.G, color.B);
    }

    /// <summary>
    /// Creates a rounded rectangular graphics path.
    /// </summary>
    /// <param name="rect">The rectangle to round.</param>
    /// <param name="radius">The radius of the corners.</param>
    /// <returns>A graphics path containing the rounded rectangle.</returns>
    private static GraphicsPath RoundedPath(RectangleF rect, float radius)
    {
        var path = new GraphicsPath();

        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }

        float diameter = radius * 2f;

        path.AddArc(rect.Left, rect.Top, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Top, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.Left, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }
    #endregion
}