using Microsoft.Extensions.Logging;
using Provident.Foundations.Events.Arguments;
using Provident.Foundations.Events.Delegates;
using Provident.Foundations.Logging;
using Provident.Foundations.WinForms.MessageBoxService;

namespace Provident.Foundations.WinForms.Controls;

#pragma warning disable CS4014

/// <summary>
/// Provides the standard base control definition for container/panel Controls in UI applications.
/// </summary>
public class ProvidentContainerPanel : ContainerControl, IExceptionEventControl
{
    #region Public Events
    /// <summary>
    /// Occurs when an <see cref="Exception"/> is caught during execution of the control.
    /// </summary>
    public event ExceptionEventHandler? ExecutionError;

    /// <summary>
    /// Occurs when the control is loaded.
    /// </summary>
    public event EventHandler? Load;

    /// <summary>
    /// Occurs when the content of the control is changed, and a parent
    /// container needs to be notified.
    /// </summary>
    public event EventHandler? ContentChanged;

    /// <summary>
    /// Occurs when the initial load is completed.
    /// </summary>
    public event EventHandler? InitLoadComplete;

    #endregion

    #region Constants
    private const string MessageBoxNotInitializedErrorMessage =
        """
        The IMessageBoxService for this user control is not initialized.  This can indicate a critial error of failure
        on construction.  Fix th error, or ensure that the constructor of ProvidentContainerPanel is called with a valid 
        IMessageBoxService instance.
        """;
    #endregion

    #region Private Member Declarations
    /// <summary>
    /// The type name for the instance.
    /// </summary>
    private string? _typeName;

    /// <summary>
    /// Points to a method to be executed only once the handle for the
    /// control is created.
    /// </summary>
    private List<Action>? _futureExecutionTargetList;

    /// <summary>
    /// The service to display message boxes to the user.
    /// </summary>
    private IMessageBoxService? _messageBoxService;
    private readonly bool _isMessageBoxServiceLocal = false;
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="ProvidentContainerPanel"/>
    /// class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public ProvidentContainerPanel()
    {
        _messageBoxService = new Win32MessageBoxService(this);
        _isMessageBoxServiceLocal = true;

        // Set the drawing styles for the control to support double-buffering and transparency.
        SetStyle(ControlStyles.ContainerControl, true);
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);

        // Initialize the standard basic properties for the control.
        InternalInitializeComponent();

        // Set the base font usage.
        SetFont();

        // Capture the type name of the instance for future logging / error reporting.
        _typeName = GetType().Name;

        // Create the list to store method calls to be executed in the future on the main thread.
        _futureExecutionTargetList = [];

    }
    /// <summary>
    /// Initializes a new instance of the <see cref="ProvidentContainerPanel"/>
    /// class.
    /// </summary>
    /// <param name="messageBoxService">
    /// An optional parameter to provide a message box service for the control.  If not provided, 
    /// a default Win32 message box service is created.
    /// </param>
    public ProvidentContainerPanel(IMessageBoxService? messageBoxService = null)
    {
        // Set the reference or create the service,
        if (messageBoxService is not null)
        {
            _messageBoxService = messageBoxService;
        }
        else
        {
            _messageBoxService = new Win32MessageBoxService(this);
            _isMessageBoxServiceLocal = true;
        }

        // Set the drawing styles for the control to support double-buffering and transparency.
        SetStyle(ControlStyles.ContainerControl, true);
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);

        // Initialize the standard basic properties for the control.
        InternalInitializeComponent();

        // Set the base font usage.
        SetFont();

        // Capture the type name of the instance for future logging / error reporting.
        _typeName = GetType().Name;

        // Create the list to store method calls to be executed in the future on the main thread.
        _futureExecutionTargetList = [];
    }

    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposing">
    /// <c>true</c> to release both managed and unmanaged resources;
    /// <c>false</c> to release only unmanaged resources.
    /// </param>
    protected override void Dispose(bool disposing)
    {
        if (!IsDisposed && disposing)
        {
            if (_isMessageBoxServiceLocal)
            {
                _messageBoxService?.Dispose();
            }
            _futureExecutionTargetList?.Clear();
        }

        _messageBoxService = null;
        _futureExecutionTargetList = null;
        _typeName = null;
        base.Dispose(disposing);
    }
    #endregion

    #region Event Methods
    /// <summary>
    /// Raises the <see cref="ContentChanged" /> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> instance containing the event data.
    /// </param>
    protected virtual void OnContentChanged(EventArgs e)
    {
        ContinueInMainThread(() => { ContentChanged?.Invoke(this, e); });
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
    /// Raises the <see cref="InitLoadComplete" /> event.
    /// </summary>
    /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
    protected virtual void OnInitLoadComplete(EventArgs e)
    {
        FoundationDebug.WriteLine(_typeName + "::OnInitLoadComplete()");
        InitLoadComplete?.Invoke(this, e);
    }
    #endregion

    #region Protected Method Overrides

    /// <summary>
    /// Raises the <see cref="UserControl.Load"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> instance containing the event data.
    /// </param>
    protected virtual void OnLoad(EventArgs e)
    {
        
        if (_typeName != null)
            FoundationDebug.WriteLine(_typeName);

        // Complete the standard Windows load.
        FoundationDebug.WriteLine(_typeName + "::OnLoad()");
        Load?.Invoke(this, e);
        Application.DoEvents();
        SuspendLayout();

        // If the handle has been created, run the dialog's startup process.
        FoundationDebug.WriteLine("IsHandleCreated: " + IsHandleCreated);
        if (IsHandleCreated && !DesignMode)
        {
            // Set the UI State before load.
            SetPreLoadState();

            // Assign the event handlers for the controls on the dialog.
            FoundationDebug.WriteLine("AssignEventHandlers()");
            AssignEventHandlers();

            // Initialize Data may be implemented synchronously or
            // asynchronously. Ensure execution proceeds sequentially.
            StartInitializeDataContentAsync();
        }
        else
        {
            ResumeLayout();
        }
    }
    /// <summary>
    /// Raises the <see cref="E:HandleCreated"/> event.
    /// </summary>
    /// <param name="e">
    /// The <see cref="EventArgs"/> instance containing the event data.
    /// </param>
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        // If there are any methods(s) waiting to be executed, execute them
        // now that the window handle has been created.
        if (!DesignMode && _futureExecutionTargetList != null && _futureExecutionTargetList.Count > 0)
        {
            foreach (Action methodPointer in _futureExecutionTargetList)
            {
                try
                {
                    methodPointer();
                }
                catch (Exception ex)
                {
                    OnExecutionError(new ExceptionEventArgs(ex));
                }
            }
            _futureExecutionTargetList?.Clear();
        }
    }
    /// <summary>
    /// Raises the <see cref="Control.HandleDestroyed" /> event.
    /// </summary>
    /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
    protected override void OnHandleDestroyed(EventArgs e)
    {
        System.Diagnostics.Debug.WriteLine(_typeName + "::OnHandleDestroyed()");
        base.OnHandleDestroyed(e);
        if (!DesignMode)
            RemoveEventHandlers();
    }
    #endregion

    #region Protected Methods for Descendant Classes To Override
    /// <summary>
    /// Called when the initial loading process is completed.
    /// </summary>
    protected virtual void OnInitLoadComplete()
    {
    }
    /// <summary>
    /// Assigns the event handlers for the controls on the dialog.
    /// </summary>
    protected virtual void AssignEventHandlers()
    {
    }
    /// <summary>
    /// Removes the event handlers for the controls on the dialog.
    /// </summary>
    protected virtual void RemoveEventHandlers()
    {
    }
    /// <summary>
    /// Continues the execution of the provided lambda or method in the main
    /// UI thread.
    /// </summary>
    /// <param name="target">
    /// An <see cref="Action"/> representing the code section to invoke.
    /// </param>
    protected void ContinueInMainThread(Action target)
    {
        if (!IsHandleCreated)
        {
            // We have to wait for the handle to be created before this
            // method can be invoked.
            _futureExecutionTargetList ??= [];
            if (_futureExecutionTargetList != null && !IsDisposed)
            {
                _futureExecutionTargetList.Add(target);
            }
        }
        else
        {
            if (!InvokeRequired)
            {
                try
                {
                    target();
                }
                catch (Exception ex)
                {
                    OnExecutionError(new ExceptionEventArgs(ex));
                }
            }
            else
            {
                try
                {
                    BeginInvoke(() =>
                    {
                        try
                        {
                            target();
                        }
                        catch (Exception ex)
                        {
                            OnExecutionError(new ExceptionEventArgs(ex));
                        }
                    });
                }
                catch (Exception ex)
                {
                    OnExecutionError(new ExceptionEventArgs(ex));
                }
            }
        }
    }
    /// <summary>
    /// Sets the state of the UI controls before the data content is loaded.
    /// </summary>
    protected virtual void SetPreLoadState()
    {
        FoundationDebug.WriteLine(Name + "::SetPreLoadState()");

        Cursor = Cursors.WaitCursor;

    }
    /// <summary>
    /// Sets the state of the UI controls after the data content is loaded.
    /// </summary>
    protected virtual void SetPostLoadState()
    {
        FoundationDebug.WriteLine(Name + "::SetPostLoadState()");
        Cursor = Cursors.Default;
    }
    /// <summary>
    /// When implemented in a derived class, sets the display state for the controls on the dialog based on
    /// current conditions.
    /// </summary>
    /// <remarks>
    /// This is called by <see cref="SetState"/> after <see cref="SetSecurityState"/> is called.
    /// </remarks>
    protected virtual void SetDisplayState()
    {
    }
    /// <summary>
    /// Sets the visual state of the control based on security conditions and current user status.
    /// </summary>
    /// <remarks>
    /// This is invoked by <see cref="SetState"/> in order to enforce security and role-based user permissions
    /// when needed.
    /// </remarks>
    protected virtual void SetSecurityState()
    {
    }
    /// <summary>
    /// Initializes the control and dialog state according to the form data.
    /// </summary>
    protected virtual void InitializeDataContent()
    {
    }
    /// <summary>
    /// An asynchronous method to initialize the control and dialog state
    /// according to the form data.
    /// </summary>
    protected virtual Task InitializeDataContentAsync()
    {
        return Task.FromResult(default(object));
    }
    /// <summary>
    /// Prompts the user to confirm an operation.
    /// </summary>
    /// <param name="caption">
    /// The caption to display on the message box.
    /// </param>
    /// <param name="message">
    /// The message to display on the message box.
    /// </param>
    /// <returns>
    /// <b>true</b> if the user clicks Yes, otherwise, returns <b>false</b>.
    /// </returns>
    protected bool GetUserConfirmation(string caption, string message)
    {
        if (_messageBoxService is null)
        {
            throw new NullReferenceException(MessageBoxNotInitializedErrorMessage);
        }
        return _messageBoxService.GetUserConfirmation(caption, message);
    }

    /// <summary>
    /// Displays the specified error message to the user.
    /// </summary>
    /// <param name="caption">
    /// The caption to display on the message box.
    /// </param>
    /// <param name="message">
    /// The message to display on the message box.
    /// </param>
    protected void ShowError(string caption, string message)
    {
        if (_messageBoxService is null)
        {
            throw new NullReferenceException(MessageBoxNotInitializedErrorMessage);
        }
        _messageBoxService.ShowError(caption, message);
    }
    /// <summary>
    /// Displays the specified error message to the user.
    /// </summary>
    /// <param name="caption">
    /// The caption to display on the message box.
    /// </param>
    /// <param name="message">
    /// The message to display on the message box.
    /// </param>
    protected void ShowMessage(string caption, string message)
    {
        if (_messageBoxService is null)
        {
            throw new NullReferenceException(MessageBoxNotInitializedErrorMessage);
        }
        _messageBoxService.ShowMessage(caption, message, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>
    /// Handles the generic event when the content of a control changes.
    /// </summary>
    /// <remarks>
    /// This is used in various locations to invoke <see cref="SetState"/>,
    /// so now this provides the standard event handler built-in.
    /// </remarks>
    /// <param name="sender">
    /// The sender.
    /// </param>
    /// <param name="e">
    /// The <see cref="EventArgs"/> instance containing the event data.
    /// </param>
    protected virtual void HandleGenericControlChange(object? sender, EventArgs e)
    {
        ContinueInMainThread(SetState);
    }
    #endregion

    #region Public Methods / Functions
    /// <summary>
    /// Sets the graphics object to draw items at high-quality value.
    /// </summary>
    /// <param name="g">
    /// The <see cref="Graphics"/> instance to use.
    /// </param>
    protected void SetGraphicsQuality(Graphics g)
    {
        try
        {

            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
        }
        catch(Exception ex)
        {
            OnExecutionError(new ExceptionEventArgs(ex));
        }
    }
    /// <summary>
    /// Sets the display state for the controls on the dialog based on
    /// current conditions.
    /// </summary>
    public void SetState()
    {
        SetSecurityState();
        SetDisplayState();
    }
    #endregion

    #region Private Methods / Functions
    /// <summary>
    /// Sets the font.
    /// </summary>
    private void SetFont()
    {
        Font = new Font("Segoe UI", 9.75f);
    }
    /// <summary>
    /// Performs the basic setup of the dialog from the constructor.
    /// </summary>
    private void InternalInitializeComponent()
    {
        SuspendLayout();

        // DialogBase
        ClientSize = new Size(850, 556);
        Font = new Font("Segoe UI", 9.75f);
        Name = "ProvidentContainerPanelBase";
        DoubleBuffered = true;
        ResumeLayout(false);
    }
    /// <summary>
    /// Starts the process of background asynchronous loading of any data content for the dialog.
    /// </summary>
    /// <remarks>
    /// When completed, the <see cref="FinishBackgroundLoad"/> method is invoked on the main UI thread.
    /// </remarks>
    private async Task StartInitializeDataContentAsync()
    {
        // Initialize Data may be implemented synchronously or
        // asynchronously. Ensure execution proceeds sequentially.
        FoundationDebug.WriteLine("StartInitializeDataContentAsync()");

        try
        {
            await InitializeDataContentAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            OnExecutionError(new ExceptionEventArgs(ex));
        }

        ContinueInMainThread(FinishBackgroundLoad);
    }
    /// <summary>
    /// Completes the background data loading process in the main UI thread.
    /// </summary>
    private void FinishBackgroundLoad()
    {
        FoundationDebug.WriteLine(Name + "::FinishBackgroundLoad()");
        if (IsHandleCreated && !DesignMode)
        {
            // Assign the data to the controls on the dialog.
            FoundationDebug.WriteLine("InitializeDataContent()");
            InitializeDataContent();

            // Se the visual state.
            FoundationDebug.WriteLine("SetState()");
            SetState();

            // Set the UI State after load.
            FoundationDebug.WriteLine("SetPostLoadState()");
            SetPostLoadState();
        }

        ResumeLayout();
        OnInitLoadComplete();
    }
    #endregion
}
