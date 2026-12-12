using Provident.Foundations.Events.Delegates;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>
/// Provides the signature definition for user controls that raise an exception event
/// when exceptions are caught during execution.
/// </summary>
public interface IExceptionEventControl
{
    /// <summary>
    /// Occurs when an exception is caught during execution of the control.
    /// </summary>
    event ExceptionEventHandler? ExecutionError;
}
