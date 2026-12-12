namespace Provident.Foundations.WinForms.Controls;

internal static class UiThreadDispatcher
{
    public static bool TryDispatch(Control control, Action target, Action<Exception> onError)
    {
        ArgumentNullException.ThrowIfNull(control);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(onError);

        if (control.IsDisposed || !control.IsHandleCreated)
        {
            return false;
        }

        try
        {
            if (!control.InvokeRequired)
            {
                try
                {
                    target();
                }
                catch (Exception ex)
                {
                    onError(ex);
                }
            }
            else
            {
                control.BeginInvoke(() =>
                {
                    if (control.IsDisposed)
                    {
                        return;
                    }

                    try
                    {
                        target();
                    }
                    catch (Exception ex)
                    {
                        onError(ex);
                    }
                });
            }

            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }
}
