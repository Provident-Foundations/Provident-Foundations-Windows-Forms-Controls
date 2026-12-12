using Provident.Foundations.Events.Arguments;
using Provident.Foundations.Events.Delegates;
using System.ComponentModel;

namespace Provident.Foundations.WinForms.Controls;

/// <summary>
/// Provides a descendant class of the ComboBox control as a base
/// class for loading and displaying and allowing the user to select business
/// objects.
/// </summary>
[ToolboxItem(true),
 Description("Implements a list selector for business objects.")]
public class AdvancedComboBox : ComboBox, IExceptionEventControl
{
    #region Public Events
    /// <summary>
    /// Occurs when an <see cref="Exception"/> is caught during the loading of data for
    /// the combo box.
    /// </summary>
    public event ExceptionEventHandler? DataLoadError;

    /// <summary>
    /// Occurs when an <see cref="Exception"/> is caught during execution of the control.
    /// </summary>
    public event ExceptionEventHandler? ExecutionError;
    #endregion

    private readonly DeferredActionQueue _futureExecutionTargetList = new();

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="AdvancedComboBox"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public AdvancedComboBox() : base()
    {
    }

    /// <summary>
    /// Releases the resources used by the control.
    /// </summary>
    /// <param name="disposing"><see langword="true"/> to release managed resources; otherwise <see langword="false"/>.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _futureExecutionTargetList.Clear();
        }

        base.Dispose(disposing);
    }
    #endregion

    #region Protected Properties
    /// <summary>
    /// Gets the parent form handle.
    /// </summary>
    /// <value>
    /// The parent form handle, or <see cref="IntPtr.Zero"/>.
    /// </value>
    [Browsable(false),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    protected virtual IntPtr ParentFormHandle
    {
        get
        {
            IntPtr value = IntPtr.Zero;
            Control? parent = Parent;
            while ((parent != null) && (parent is Form))
                parent = parent.Parent;

            if (parent != null)
                value = parent.Handle;

            return value;
        }
    }
    #endregion

    #region Protected Methods / Functions
    /// <summary>
    /// Creates and assigns the event handlers for the controls on the control.
    /// </summary>
    protected virtual void AssignEventHandlers()
    {
    }

    /// <summary>
    /// Raises the <see cref="Control.VisibleChanged" /> event.
    /// </summary>
    /// <remarks>
    /// When the control becomes visible, the <see cref="SetState"/> method is invoked.
    /// </remarks>
    /// <param name="e">
    /// The <see cref="EventArgs"/> instance containing the event data.
    /// </param>
    protected override void OnVisibleChanged(EventArgs e)
    {
        try
        {
            base.OnVisibleChanged(e);
        }
        catch (Exception ex)
        {
            OnExecutionError(new ExceptionEventArgs(ex));
        }

        UiThreadDispatcher.TryDispatch(this, () =>
        {
            if (!DesignMode && Visible)
            {
                SetState();
            }
        }, ex => OnExecutionError(new ExceptionEventArgs(ex)));
    }

    /// <summary>
    /// Raises the <see cref="Control.HandleCreated" /> event.
    /// </summary>
    /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        Action[] queuedTargets = _futureExecutionTargetList.Drain();

        foreach (Action target in queuedTargets)
        {
            if (IsDisposed)
            {
                break;
            }

            UiThreadDispatcher.TryDispatch(this, target, ex => OnExecutionError(new ExceptionEventArgs(ex)));
        }
    }

    /// <summary>
    /// Raises the <see cref="Control.HandleDestroyed" /> event.
    /// </summary>
    /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
    protected override void OnHandleDestroyed(EventArgs e)
    {
        base.OnHandleDestroyed(e);
        if (!DesignMode)
            RemoveEventHandlers();
    }

    /// <summary>
    /// Raises the <see cref="DataLoadError"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="ExceptionEventArgs"/> instance containing the related Exception.
    /// </param>
    protected virtual void OnDataLoadError(ExceptionEventArgs e)
    {
        DataLoadError?.Invoke(this, e);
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
    /// Provides a method to initialize the content of the control when it is first loaded.
    /// </summary>
    protected virtual void InitializeDataContent()
    {
    }

    /// <summary>
    /// Provides an asynchronous method to initialize the content of the control when it is first loaded.
    /// </summary>
    protected virtual Task LoadDataContentAsync()
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// Initializes the content of the control when it is first loaded.
    /// </summary>
    protected virtual void AssignDataContentToControls()
    {
    }
    /// <summary>
    /// Ensures the specified method call occurs in the Main UI thread.
    /// </summary>
    /// <param name="target">The target.</param>
    protected void ContinueInMainThread(Action target)
    {
        if (IsDisposed)
        {
            return;
        }

        if (!IsHandleCreated)
        {
            if (!IsDisposed)
            {
                _futureExecutionTargetList.Enqueue(target);
            }
            return;
        }

        UiThreadDispatcher.TryDispatch(this, target, ex => OnExecutionError(new ExceptionEventArgs(ex)));
    }
    /// <summary>
    /// Provides a generic event handler for when the control content changes.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
    protected virtual void HandleGenericControlContentChange(object sender, EventArgs e)
    {
        SetState();
    }
    /// <summary>
    /// Sets the state of the UI before the data content is loaded.
    /// </summary>
    public virtual void SetPreloadState()
    {
    }
    /// <summary>
    /// Sets the state of the UI after the data content is loaded.
    /// </summary>
    public virtual void SetPostloadState()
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
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Provides an asynchronous method for refreshing the content of the list.
    /// </summary>
    /// <remarks>
    /// When overridden in a derived class, this method will implement the
    /// asynchronous data source load of the content.
    /// </remarks>
    public async Task RefreshListContentAsync()
    {
        ContinueInMainThread(SetPreloadState);

        try
        {
            await LoadDataContentAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            ContinueInMainThread(() =>
            {
                OnDataLoadError(new ExceptionEventArgs(ex));
            });
        }

        if (IsDisposed)
        {
            return;
        }

        ContinueInMainThread(() =>
        {
            try
            {
                AssignDataContentToControls();
                SetPostloadState();
                SetState();
            }
            catch (Exception ex)
            {
                OnExecutionError(new ExceptionEventArgs(ex));
            }
        });
    }
    #endregion
}