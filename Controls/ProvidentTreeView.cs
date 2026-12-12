using Provident.Foundations.Events.Arguments;
using Provident.Foundations.Events.Delegates;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>
/// Provides an implementation of the Windows Forms Tree View.
/// </summary>
/// <seealso cref="TreeView" />
public class ProvidentTreeView : TreeView, IExceptionEventControl
{
    #region Public Events
    /// <summary>
    /// Occurs when an <see cref="Exception"/> is caught during execution of the control.
    /// </summary>
    public event ExceptionEventHandler? ExecutionError;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="ProvidentTreeView"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public ProvidentTreeView()
    {
    }

    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (!IsDisposed && disposing)
        {
            ReleaseResources();
        }

        base.Dispose(disposing);
    }
    #endregion

    #region Protected Methods        
    /// <summary>
    /// Raises the <see cref="Control.CreateControl" /> method.
    /// </summary>
    protected override void OnCreateControl()
    {
        base.OnCreateControl();

        SuspendLayout();
        if (!DesignMode)
        {
            // Load the data either synchronously or asynchronously, based on the user
            // implementation.
            Task asyncTask = InitializeContentAsync();
            if (asyncTask.Status != TaskStatus.RanToCompletion)
            {
                try
                {
                    asyncTask.GetAwaiter().OnCompleted(ContinueLoad);
                }
                catch(Exception ex)
                {
                    OnExecutionError(new ExceptionEventArgs(ex));   
                }
            }
            else
            {
                try
                {
                    ContinueLoad();
                }
                catch (Exception ex)
                {
                    OnExecutionError(new ExceptionEventArgs(ex));
                }
            }
        }
        ResumeLayout();
    }

    /// <summary>
    /// Continues the load process synchronously.
    /// </summary>
    private void ContinueLoad()
    {
        try
        {
            InitializeContent();
            AssignEventHandlers();
            SetState();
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
    protected virtual void OnExecutionError(ExceptionEventArgs e)
    {
        ExecutionError?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="E:System.Windows.Forms.Control.HandleDestroyed" /> event.
    /// </summary>
    /// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
    protected override void OnHandleDestroyed(EventArgs e)
    {
        base.OnHandleDestroyed(e);
        RemoveEventHandlers();
    }
    /// <summary>
    /// Creates and assigns the event handlers for the controls on the control.
    /// </summary>
    protected virtual void AssignEventHandlers()
    {

    }
    /// <summary>
    /// Ensures the specified method is executed in the main UI thread.
    /// </summary>
    /// <param name="actionToExecute">The action to execute.</param>
    protected void ContinueInMainThread(Action actionToExecute)
    {
        if (IsHandleCreated)
        {
            try
            {
                if (InvokeRequired)
                    BeginInvoke(actionToExecute);
                else
                    actionToExecute();
            }
            catch (Exception ex)
            {
                OnExecutionError(new ExceptionEventArgs(ex));
            }
        }
    }
    /// <summary>
    /// Initializes the content of the control when it is first loaded.
    /// </summary>
    protected virtual void InitializeContent()
    {

    }
#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
    /// <summary>
    /// Provides an asynchronous method to initialize the content of the control when it is first loaded.
    /// </summary>
    protected virtual async Task InitializeContentAsync()
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
    {
    }
    /// <summary>
    /// Sets the visual state of the control based on current conditions.
    /// </summary>
    protected virtual void SetState()
    {

    }
    /// <summary>
    /// Removes the event handlers for the controls on the control.
    /// </summary>
    protected virtual void RemoveEventHandlers()
    {

    }
    /// <summary>
    /// Releases any resources held before the control is closed/destroyed.
    /// </summary>
    protected virtual void ReleaseResources()
    {
    }
    /// <summary>
    /// Provides a shortcut method to set the Wait cursor for the dialog and all controls on the dialog.
    /// </summary>
    protected virtual void SetWaitCursor()
    {
        Cursor = Cursors.WaitCursor;
        foreach (Control ctl in Controls)
        {
            if (!(ctl is WebBrowser))
                ctl.Cursor = Cursors.WaitCursor;
        }
    }
    /// <summary>
    /// Provides a shortcut method to set the default (arrow) cursor for the dialog and all controls on the dialog.
    /// </summary>
    protected virtual void SetDefaultCursor()
    {
        Cursor = Cursors.Default;
        foreach (Control ctl in Controls)
            ctl.Cursor = Cursors.Default;
    }
    #endregion
}
