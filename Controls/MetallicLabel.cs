using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>Displays a decorative heading with a metallic gradient and shadow.</summary>
/// <remarks>
/// This label is intended for short, single-line headings, not ordinary body text. The fill uses
/// <see cref="Control.ForeColor"/> as its midtone. Text is positioned using <see cref="Label.TextAlign"/>
/// within the padded client area. Path-based text does not provide the same
/// layout, shaping, mnemonic handling, or automatic sizing as a standard label. Set
/// <see cref="Label.AutoSize"/> to <see langword="false"/> and allow space for the shadow.
/// The standard <see cref="Control.Paint"/> event is not raised by this custom renderer.
/// </remarks>
[ToolboxItem(true)]
[DefaultProperty(nameof(Text))]
[Description("A decorative label with metallic text and a drop shadow.")]
public class MetallicLabel : Label
{
    private Color _gradientStartColor = Color.White;
    private Color _gradientDarkColor = Color.DimGray;
    private Color _gradientEndColor = Color.White;
    private LinearGradientMode _gradientDirection = LinearGradientMode.Vertical;
    private bool _shadowEnabled = true;
    private int _shadowSize;

    /// <summary>Initializes a metallic heading label.</summary>
    public MetallicLabel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor, true);
        AutoSize = false;
        ForeColor = Color.Silver;
    }

    /// <summary>Gets or sets the first gradient color, at position 0.</summary>
    [Category("Metallic Appearance"), DefaultValue(typeof(Color), "White")]
    public Color GradientStartColor
    {
        get => _gradientStartColor;
        set { if (_gradientStartColor != value) { _gradientStartColor = value; Invalidate(); } }
    }

    /// <summary>Gets or sets the gradient color at position 0.45; this is also <see cref="Control.ForeColor"/>.</summary>
    [Category("Metallic Appearance"), DefaultValue(typeof(Color), "Silver")]
    public Color GradientMidColor
    {
        get => ForeColor;
        set => ForeColor = value;
    }

    /// <summary>Gets or sets the gradient color at position 0.55.</summary>
    [Category("Metallic Appearance"), DefaultValue(typeof(Color), "DimGray")]
    public Color GradientDarkColor
    {
        get => _gradientDarkColor;
        set { if (_gradientDarkColor != value) { _gradientDarkColor = value; Invalidate(); } }
    }

    /// <summary>Gets or sets the last gradient color, at position 1.</summary>
    [Category("Metallic Appearance"), DefaultValue(typeof(Color), "White")]
    public Color GradientEndColor
    {
        get => _gradientEndColor;
        set { if (_gradientEndColor != value) { _gradientEndColor = value; Invalidate(); } }
    }

    /// <summary>Gets or sets the direction of the text gradient.</summary>
    /// <exception cref="InvalidEnumArgumentException">The value is not a valid gradient direction.</exception>
    [Category("Metallic Appearance"), DefaultValue(LinearGradientMode.Vertical)]
    public LinearGradientMode GradientDirection
    {
        get => _gradientDirection;
        set
        {
            if (!Enum.IsDefined(value))
                throw new InvalidEnumArgumentException(nameof(value), (int)value, typeof(LinearGradientMode));
            if (_gradientDirection == value) return;
            _gradientDirection = value;
            Invalidate();
        }
    }

    /// <summary>Gets or sets whether to draw the shadow.</summary>
    [Category("Metallic Shadow"), DefaultValue(true)]
    public bool ShadowEnabled
    {
        get => _shadowEnabled;
        set { if (_shadowEnabled != value) { _shadowEnabled = value; Invalidate(); } }
    }

    /// <summary>Gets or sets the shadow's soft edge radius in 96-DPI pixels, clamped to 0 through 20. Zero uses a sharp shadow.</summary>
    [Category("Metallic Shadow"), DefaultValue(0)]
    public int ShadowSize
    {
        get => _shadowSize;
        set
        {
            int size = Math.Clamp(value, 0, 20);
            if (_shadowSize == size) return;
            _shadowSize = size;
            Invalidate();
        }
    }

    /// <summary>Paints the metallic text over the control background.</summary>
    /// <param name="e">The paint event data.</param>
    protected override void OnPaint(PaintEventArgs e)
    {
        if (string.IsNullOrEmpty(Text) || ClientSize.Width <= 0 || ClientSize.Height <= 0)
            return;

        Rectangle textRectangle = new(
            Padding.Left,
            Padding.Top,
            ClientSize.Width - Padding.Horizontal,
            ClientSize.Height - Padding.Vertical);
        if (textRectangle.Width <= 0 || textRectangle.Height <= 0)
            return;

        ContentAlignment alignment = RtlTranslateContent(TextAlign);
        Graphics graphics = e.Graphics;
        using var format = (StringFormat)StringFormat.GenericTypographic.Clone();
        format.Alignment = alignment switch
        {
            ContentAlignment.TopCenter or ContentAlignment.MiddleCenter or ContentAlignment.BottomCenter => StringAlignment.Center,
            ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight => StringAlignment.Far,
            _ => StringAlignment.Near
        };
        format.LineAlignment = alignment switch
        {
            ContentAlignment.MiddleLeft or ContentAlignment.MiddleCenter or ContentAlignment.MiddleRight => StringAlignment.Center,
            ContentAlignment.BottomLeft or ContentAlignment.BottomCenter or ContentAlignment.BottomRight => StringAlignment.Far,
            _ => StringAlignment.Near
        };
        format.FormatFlags |= StringFormatFlags.NoWrap;
        using var textPath = new GraphicsPath();
        float emSize = Font.SizeInPoints * graphics.DpiY / 72f;
        textPath.AddString(Text, Font.FontFamily, (int)Font.Style, emSize, textRectangle, format);
        if (textPath.PointCount == 0) return;
        RectangleF textBounds = textPath.GetBounds();
        if (textBounds.Width <= 0 || textBounds.Height <= 0) return;

        GraphicsState state = graphics.Save();
        try
        {
            // Bound temporary memory; very large controls use direct antialiased vector rendering.
            const int sampleScale = 2;
            if ((long)ClientSize.Width * ClientSize.Height <= 2_000_000 &&
                ClientSize.Width <= 8191 && ClientSize.Height <= 8191)
            {
                using var image = new Bitmap(ClientSize.Width * sampleScale, ClientSize.Height * sampleScale, PixelFormat.Format32bppPArgb);
                using (Graphics canvas = Graphics.FromImage(image))
                {
                    canvas.ScaleTransform(sampleScale, sampleScale);
                    DrawText(canvas, textPath, textBounds, graphics.DpiX / 96f, graphics.DpiY / 96f, sampleScale);
                }
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.DrawImage(image, ClientRectangle, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
            }
            else
            {
                DrawText(graphics, textPath, textBounds, graphics.DpiX / 96f, graphics.DpiY / 96f, 1);
            }
        }
        finally
        {
            graphics.Restore(state);
        }
    }

    private void DrawText(Graphics graphics, GraphicsPath textPath, RectangleF textBounds, float scaleX, float scaleY, int sampleScale)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.CompositingQuality = CompositingQuality.HighQuality;

        if (_shadowEnabled)
        {
            using var shadowPath = (GraphicsPath)textPath.Clone();
            using var offset = new Matrix();
            offset.Translate(2f * scaleX, 3f * scaleY);
            shadowPath.Transform(offset);
            if (_shadowSize == 0)
            {
                using var shadow = new SolidBrush(Color.FromArgb(110, Color.Black));
                graphics.FillPath(shadow, shadowPath);
            }
            else
            {
                DrawBlurredShadow(graphics, shadowPath, scaleX, scaleY, sampleScale);
            }
        }

        using var fill = new LinearGradientBrush(textBounds, _gradientStartColor, _gradientEndColor, _gradientDirection);
        fill.WrapMode = WrapMode.TileFlipXY;
        fill.InterpolationColors = new ColorBlend
        {
            Colors = [_gradientStartColor, ForeColor, _gradientDarkColor, _gradientEndColor],
            Positions = [0f, 0.45f, 0.55f, 1f]
        };
        using var outline = new Pen(Color.FromArgb(180, Color.Black), scaleX) { LineJoin = LineJoin.Round };
        graphics.DrawPath(outline, textPath);
        graphics.FillPath(fill, textPath);
    }

    private void DrawBlurredShadow(Graphics graphics, GraphicsPath shadowPath, float scaleX, float scaleY, int sampleScale)
    {
        int paddingX = (int)System.Math.Ceiling(_shadowSize * scaleX) + 2;
        int paddingY = (int)System.Math.Ceiling(_shadowSize * scaleY) + 2;
        RectangleF pathBounds = shadowPath.GetBounds();
        pathBounds.Inflate(paddingX, paddingY);
        Rectangle effect = Rectangle.Intersect(ClientRectangle, Rectangle.Ceiling(pathBounds));
        const int tileSize = 512;
        for (int y = effect.Top; y < effect.Bottom; y += tileSize)
        {
            for (int x = effect.Left; x < effect.Right; x += tileSize)
            {
                var tile = new Rectangle(x, y, Math.Min(tileSize, effect.Right - x), Math.Min(tileSize, effect.Bottom - y));
                Rectangle area = Rectangle.Inflate(tile, paddingX, paddingY);
                DrawShadowTile(graphics, shadowPath, tile, area, scaleX, scaleY, sampleScale);
            }
        }
    }

    private void DrawShadowTile(Graphics graphics, GraphicsPath shadowPath, Rectangle tile, Rectangle area, float scaleX, float scaleY, int sampleScale)
    {
        int width = checked(area.Width * sampleScale);
        int height = checked(area.Height * sampleScale);
        using var mask = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
        using (Graphics canvas = Graphics.FromImage(mask))
        {
            canvas.SmoothingMode = SmoothingMode.AntiAlias;
            canvas.ScaleTransform(sampleScale, sampleScale);
            canvas.TranslateTransform(-area.X, -area.Y);
            canvas.FillPath(Brushes.White, shadowPath);
        }

        byte[] alpha = new byte[checked(width * height)];
        BitmapData data = mask.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
        try
        {
            byte[] row = new byte[checked(width * 4)];
            for (int y = 0; y < height; y++)
            {
                Marshal.Copy(IntPtr.Add(data.Scan0, y * data.Stride), row, 0, row.Length);
                for (int x = 0; x < width; x++) alpha[y * width + x] = row[x * 4 + 3];
            }
            
            int radiusX = (int)Math.Round(_shadowSize * scaleX * sampleScale);
            int radiusY = (int)Math.Round(_shadowSize * scaleY * sampleScale);
            byte[] scratch = new byte[alpha.Length];
            for (int pass = 0; pass < 3; pass++)
            {
                BlurHorizontal(alpha, scratch, width, height, radiusX / 3 + (pass < radiusX % 3 ? 1 : 0));
                BlurVertical(scratch, alpha, width, height, radiusY / 3 + (pass < radiusY % 3 ? 1 : 0));
            }

            Array.Clear(row);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++) row[x * 4 + 3] = (byte)((alpha[y * width + x] * 110 + 127) / 255);
                Marshal.Copy(row, 0, IntPtr.Add(data.Scan0, y * data.Stride), row.Length);
            }
        }
        finally
        {
            mask.UnlockBits(data);
        }

        GraphicsState state = graphics.Save();
        try
        {
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.DrawImage(mask, tile, (tile.X - area.X) * sampleScale, (tile.Y - area.Y) * sampleScale,
                tile.Width * sampleScale, tile.Height * sampleScale, GraphicsUnit.Pixel);
        }
        finally
        {
            graphics.Restore(state);
        }
    }

    private static void BlurHorizontal(byte[] source, byte[] destination, int width, int height, int radius)
    {
        int divisor = 2 * radius + 1;
        for (int y = 0; y < height; y++)
        {
            int row = y * width;
            int sum = 0;
            for (int x = 0; x <= Math.Min(radius, width - 1); x++) sum += source[row + x];
            for (int x = 0; x < width; x++)
            {
                destination[row + x] = (byte)((sum + divisor / 2) / divisor);
                if (x - radius >= 0) sum -= source[row + x - radius];
                if (x + radius + 1 < width) sum += source[row + x + radius + 1];
            }
        }
    }

    private static void BlurVertical(byte[] source, byte[] destination, int width, int height, int radius)
    {
        int divisor = 2 * radius + 1;
        for (int x = 0; x < width; x++)
        {
            int sum = 0;
            for (int y = 0; y <= Math.Min(radius, height - 1); y++) sum += source[y * width + x];
            for (int y = 0; y < height; y++)
            {
                destination[y * width + x] = (byte)((sum + divisor / 2) / divisor);
                if (y - radius >= 0) sum -= source[(y - radius) * width + x];
                if (y + radius + 1 < height) sum += source[(y + radius + 1) * width + x];
            }
        }
    }
}
