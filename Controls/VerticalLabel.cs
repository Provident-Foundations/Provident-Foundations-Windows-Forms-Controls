using Provident.Foundations.Events.Arguments;
using Provident.Foundations.Events.Delegates;
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>
/// Provides a control for drawing a vertical label.
/// </summary>
/// <seealso cref="Label" />
[ToolboxItem(true),
 Description("Provides a label for displaying vertical text.")]
public sealed class VerticalLabel : Label, IExceptionEventControl
{
    #region Public Events
    /// <summary>
    /// Occurs when an <see cref="Exception"/> is caught during execution of the control.
    /// </summary>
    public event ExceptionEventHandler? ExecutionError;
    #endregion

    #region Protected Member Overrides
    /// <summary>
    /// Raises the <see cref="System.Windows.Forms.Control.Paint" /> event.
    /// </summary>
    /// <param name="e">A <see cref="System.Windows.Forms.PaintEventArgs" /> that contains the event data.</param>
    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        try
        {
            SizeF size = g.MeasureString(Text, Font);

            int height = (int)size.Height / 2;
            int transformX = (height - (height / 2)) - 2;

            g.TranslateTransform(transformX, Height - 4);
            g.RotateTransform(-90);

            g.CompositingQuality = CompositingQuality.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Color cColor = Color.FromArgb(65, ForeColor.R, ForeColor.G, ForeColor.B);
            g.DrawString(Text, Font, new SolidBrush(cColor), 1, 1);
            g.DrawString(Text, Font, new SolidBrush(ForeColor), 0, 0);
        }
        catch(Exception ex)
        {
            OnExecutionError(new ExceptionEventArgs(ex));
        }
    }

    /// <summary>
    /// Raises the <see cref="ExecutionError"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="ExceptionEventArgs"/> instance containing the related Exception.
    /// </param>
    private void OnExecutionError(ExceptionEventArgs e)
    {
        ExecutionError?.Invoke(this, e);
    }
    #endregion
}