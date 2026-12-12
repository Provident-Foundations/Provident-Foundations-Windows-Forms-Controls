using Provident.Foundations.Events.Arguments;
using Provident.Foundations.Events.Delegates;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>
/// Provides an override of <see cref="Control"/> that captures the ID of the main UI thread.
/// </summary>
/// <seealso cref="Control" />
public class ThreadAwareControl : Control, IExceptionEventControl
{
    /// <summary>
    /// Occurs when an <see cref="Exception"/> is caught during execution of the control.
    /// </summary>
    public event ExceptionEventHandler? ExecutionError;

    /// <summary>
    /// The managed ID of the main UI thread.
    /// </summary>
    private readonly int _id;

    /// <summary>
    /// Initializes a new instance of the <see cref="ThreadAwareControl"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public ThreadAwareControl()
    {
        _id = Environment.CurrentManagedThreadId;
    }
    /// <summary>
    /// Gets the ID of the thread the control was created on.
    /// </summary>
    /// <value>
    /// An integer containing the managed thread ID value.
    /// </value>
    public int ThreadId => _id;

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

}

