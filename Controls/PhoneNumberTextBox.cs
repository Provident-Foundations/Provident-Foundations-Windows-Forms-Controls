using Provident.Foundations.Common;
using Provident.Foundations.Events.Arguments;
using Provident.Foundations.Events.Delegates;
using Provident.Foundations.WinForms.Controls.Behaviors;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>
/// Provides a text box implementation for entering US phone number values.
/// </summary>
/// <seealso cref="TextBox" />
public class PhoneNumberTextBox : TextBox, IExceptionEventControl
{
    #region Public Event Declarations
    /// <summary>
    /// Occurs when an <see cref="Exception"/> is caught during execution of the control.
    /// </summary>
    public event ExceptionEventHandler? ExecutionError;
    #endregion

    #region Private Member Declarations
    /// <summary>
    /// The default phone number value.
    /// </summary>
    private const string PlaceholderValue = "(000) 000 - 0000";
    /// <summary>
    /// The behavior to implement.
    /// </summary>
    private PhoneNumberTextBehavior? _behavior;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="PhoneNumberTextBox"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public PhoneNumberTextBox()
    {
        _behavior = new PhoneNumberTextBehavior();
        PlaceholderText = PlaceholderValue;
    }
    /// <summary>
    /// Releases the unmanaged resources used by the <see cref="T:System.Windows.Forms.Control" /> and its child controls and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing">
    /// <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources. </param>
    protected override void Dispose(bool disposing)
    {
        if (!IsDisposed && disposing)
        {
            _behavior?.Dispose();
        }

        _behavior = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets a value indicating whether the content entry is valid.
    /// </summary>
    /// <value>
    ///   <c>true</c> if the phone number in this instance valid; otherwise, <c>false</c>.
    /// </value>
    public bool IsValid
    {
        get
        {
            USPhoneNumber number = new(Text);
            return !number.IsNaPN;
        }
    }
    #endregion

    #region Event Methods
    /// <summary>
    /// Raises the <see cref="ExecutionError"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="ExceptionEventArgs"/> instance containing the related Exception.
    /// </param>
    protected virtual void OnExecutionError(ExceptionEventArgs e)
    {
        ExecutionError?.Invoke(this, e);
    }
    #endregion

    #region Protected Method Overrides
    /// <summary>
    /// Raises the <see cref="Control.TextChanged" /> event.
    /// </summary>
    /// <remarks>
    /// This is used to ensure pasted and other invalid content does not get into the box.
    /// </remarks>
    /// <param name="e">
    /// An <see cref="EventArgs" /> instance that contains the event data.
    /// </param>
    protected override void OnTextChanged(EventArgs e)
    {
        int cursorPos = SelectionStart;

        try
        {
            base.OnTextChanged(e);
            Text = _behavior?.EnsureFormat(Text);
        }
        catch(Exception ex)
        {
            OnExecutionError(new ExceptionEventArgs(ex));
        }

        SelectionStart = cursorPos;
    }
    /// <summary>
    /// Raises the <see cref="Control.KeyPress" /> event.
    /// </summary>
    /// <remarks>
    /// This is used to filter the characters typed by the user.
    /// </remarks>
    /// <param name="e">
    /// The <see cref="KeyPressEventArgs"/> instance containing the event data.
    /// </param>
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        try
        {
            if ((e.KeyChar == (char)8) || (e.KeyChar == (char)13))
                e.Handled = false;
            else
            {
                if (_behavior != null)
                {
                    TextCharacterOpResult result = _behavior.ProcessCharacterAtLocation(e.KeyChar, Text, SelectionStart);
                    if (result.NewText != null)
                    {
                        Text = result.NewText;
                        SelectionStart = result.CursorPosition;
                    }

                    e.Handled = result.SetEventToHandled;
                }
                else
                    base.OnKeyPress(e);
            }
        }
        catch (Exception ex)
        {
            OnExecutionError(new ExceptionEventArgs(ex));
        }
    }
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Gets the phone number from the text entry.
    /// </summary>
    /// <returns>
    /// A <see cref="USPhoneNumber"/> instance containing the parsed content of the
    /// <see cref="Control.Text"/> value.
    /// </returns>
    public USPhoneNumber GetNumber()
    {
        return new USPhoneNumber(Text);
    }
    #endregion
}
