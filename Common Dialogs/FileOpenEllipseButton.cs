using Provident.Foundations.WinForms.Controls;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace Provident.Foundations.WinForms.CommonDialogs;

/// <summary>
/// Provides an ellipsis button control that can be used to open a file dialog for selecting a file to 
/// open. This control is typically used in conjunction with a text box to allow users to browse for a 
/// file and display the selected file path in the text box.
/// </summary>
/// <seealso cref="ProvidentButton" />
/// <seealso cref="OpenFileDialog" />
public class FileOpenEllipseButton : ProvidentButton, IOpenFileProfile
{
    #region Private Member Declarations
    /// <summary>
    /// The ellipsis / button text.
    /// </summary>
    private const string Ellipsis = "...";

    /// <summary>
    /// The profile containing the parameters for the Open File dialog.
    /// </summary>
    private IOpenFileProfile _profile = new OpenFileProfile();
    #endregion

    #region Constructor / Dispose Methods
    /// <summary>
    /// Initializes a new instance of the <see cref="FileOpenEllipseButton"/> class.
    /// </summary>
    /// <remarks>
    /// This is the default constructor.
    /// </remarks>
    public FileOpenEllipseButton()
    {
        _profile = new OpenFileProfile();
        InitializeComponent();
    }

    /// <summary>
    /// Releases the unmanaged resources used by the <see cref="T:System.Windows.Forms.ButtonBase" /> and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        _profile?.Dispose();
        base.Dispose(disposing);
    }
    #endregion

    #region Public Properties
    /// <summary>
    /// Gets or sets a value indicating whether the dialog automatically appends
    /// the default extension to a file name that has no extension.
    /// </summary>
    /// <value>
    /// <c>true</c> to append <see cref="DefaultExt" /> automatically; otherwise, <c>false</c>.
    /// </value>
    [Browsable(true),
     Description("Automatically appends the default file extension to a file name without an extension."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool AddExtension { get => _profile.AddExtension; set =>_profile.AddExtension = value; }

    /// <summary>
    /// Gets or sets a value indicating whether the selected file is added
    /// to the Windows recent-document list after the dialog succeeds.
    /// </summary>
    /// <value>
    /// <c>true</c> to add the selected file to the recent-document list; otherwise, <c>false</c>.
    /// </value>
    [Browsable(true),
        Description("Adds the selected file to the Windows recent-document list."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool AddToRecent { get => _profile.AddToRecent; set =>_profile.AddToRecent = value; }

    /// <summary>
    /// Gets or sets a value indicating whether the dialog can use the
    /// newer operating-system presentation and behavior.
    /// </summary>
    /// <value>
    /// <c>true</c> to allow automatic use of the modern dialog presentation; otherwise, <c>false</c>.
    /// </value>
    [Browsable(true),
        Description("Allows the file dialog to use the newer operating-system presentation."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool AutoUpgradeEnabled { get => _profile.AutoUpgradeEnabled; set =>_profile.AutoUpgradeEnabled = value; }

    /// <summary>
    /// Gets or sets a value indicating whether the dialog warns when the
    /// user enters a file name that does not exist.
    /// </summary>
    /// <value>
    /// <c>true</c> to display a warning for a nonexistent file name; otherwise, <c>false</c>.
    /// </value>
    [Browsable(true),
        Description("Warns the user when an entered file name does not exist."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool CheckFileExists { get => _profile.CheckFileExists; set =>_profile.CheckFileExists = value; }

    /// <summary>
    /// Gets or sets a value indicating whether the dialog warns when the
    /// user enters a directory path that does not exist.
    /// </summary>
    /// <value>
    /// <c>true</c> to display a warning for a nonexistent directory path; otherwise, <c>false</c>.
    /// </value>
    [Browsable(true),
        Description("Warns the user when an entered directory path does not exist."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool CheckPathExists { get => _profile.CheckPathExists; set =>_profile.CheckPathExists = value; }

    /// <summary>
    /// Gets or sets the default extension appended to file names when
    /// <see cref="AddExtension" /> is enabled.
    /// </summary>
    /// <value>
    /// The extension without a leading period, or <c>null</c> if no default extension is used.
    /// </value>
    [Browsable(true),
        Description("Specifies the default file extension appended by the dialog."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? DefaultExt { get => _profile.DefaultExt; set =>_profile.DefaultExt = value; }

    /// <summary>
    /// Gets or sets the current file name filter string, which determines the choices
    /// that appear in the "Open file type" or "Files of type" box in the dialog box.
    /// </summary>
    /// <value>
    /// A string containing filter patterns and descriptions, such as "Text files (*.txt)|*.txt|All files (*.*)|*.*". Each pattern is separated by a vertical bar (|). The description of each filter pattern is optional. If the description is not included, the pattern itself is used as the description. If the filter string is not valid, the dialog box displays all files.
    /// </value>
    [Browsable(true),
        Description("Sets the file-name patterns and descriptions shown in the file-type list."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Filter { get => _profile.Filter; set =>_profile.Filter = value; }

    /// <summary>
    /// Gets or sets the index of the filter.
    /// </summary>
    /// <value>
    /// An integer specifying the index of the file filter to default to.  If the value is less than zero (0),
    /// or the value is greater than the number of filters specified in the <see cref="Filter" /> property,
    /// the first filter is used by default.
    /// </value>
    [Browsable(true),
        Description("Sets the one-based index of the initially selected file filter."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int FilterIndex { get => _profile.FilterIndex; set =>_profile.FilterIndex = value; }

    /// <summary>
    /// Gets or sets the initial directory.
    /// </summary>
    /// <value>
    /// A string specifying the initial directory displayed by the dialog. This can be a fully qualified path,
    /// such as "C:\My Documents", or a special folder name, such as "Desktop". If the value is <b>null</b> or
    /// an empty string, the current directory is used as the initial directory. If the specified directory
    /// does not exist, the dialog box will display the current directory instead.
    /// </value>
    [Browsable(true),
        Description("Sets the directory initially displayed when the file dialog opens."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? InitialDirectory { get => _profile.InitialDirectory; set =>_profile.InitialDirectory = value; }

    /// <summary>
    /// Gets or sets a value indicating whether the dialog box allows multiple files
    /// to be selected.
    /// </summary>
    /// <value>
    /// <c>true</c> if the dialog box allows multiple files to be selected together or concurrently;
    /// otherwise, <b>false</b>. The default value is false.
    /// </value>
    [Browsable(true),
        Description("Allows the user to select multiple files in the file dialog."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Multiselect { get => _profile.Multiselect; set =>_profile.Multiselect = value; }

    /// <summary>
    /// Gets or sets a value indicating whether the read-only check box is selected.
    /// </summary>
    /// <value>
    /// <c>true</c> if the read-only check box is selected; otherwise, false. The default value,
    /// is <c>false</c>.
    /// </value>
    [Browsable(true),
        Description("Sets whether the dialog's read-only check box is initially selected."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ReadOnlyChecked { get => _profile.ReadOnlyChecked; set =>_profile.ReadOnlyChecked = value; }

    /// <summary>
    /// Gets or sets a value indicating whether to restore the current directory to its original value.
    /// </summary>
    /// <value>
    /// <c>true</c> to restore the current directory to its original value if the user changed the directory
    /// while searching for files; otherwise, <c>false</c>. The default value is <c>false</c>.
    /// </value>
    [Browsable(true),
        Description("Restores the previous current directory after the dialog closes."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool RestoreDirectory { get => _profile.RestoreDirectory; set =>_profile.RestoreDirectory = value; }

    /// <summary>
    /// Gets or sets a value indicating whether the Help button is displayed
    /// in the file dialog.
    /// </summary>
    /// <value>
    ///   <c>true</c> to show the Help button; otherwise, <b>false</b>. The default value is <b>false</b>.
    /// </value>
    [Browsable(true),
        Description("Displays the Help button in the file dialog."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowHelp { get => _profile.ShowHelp; set =>_profile.ShowHelp = value; }

    /// <summary>
    /// Gets or sets a value indicating whether to show hidden files in the dialog box.
    /// </summary>
    /// <value>
    /// <c>true</c> to show hidden files in the dialog box; otherwise, <c>false</c>. The default value
    /// is <c>false</c>.
    /// </value>
    [Browsable(true),
        Description("Shows hidden files and folders in the file dialog."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowHiddenFiles { get => _profile.ShowHiddenFiles; set =>_profile.ShowHiddenFiles = value; }

    /// <summary>
    /// Gets or sets a value indicating whether the dialog box allows to select read-only files.
    /// </summary>
    /// <value>
    /// <c>true</c> if the dialog box allows selection of read-only files; otherwise, false. The default
    /// value is <c>true</c>.
    /// </value>
    [Browsable(true),
        Description("Allows read-only files to be selected in the file dialog."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool SelectReadOnly { get => _profile.SelectReadOnly; set =>_profile.SelectReadOnly = value; }

    /// <summary>
    /// Gets or sets a value indicating whether the dialog box shows a preview for selected files.
    /// </summary>
    /// <value>
    /// <c>true</c> if the dialog box shows a preview for selected files; otherwise, false.
    /// The default value is <c>false</c>.
    /// </value>
    [Browsable(true),
        Description("Shows a preview for the file selected in the file dialog."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowPreview { get => _profile.ShowPreview; set =>_profile.ShowPreview = value; }

    /// <summary>
    /// Gets or sets a value indicating whether the dialog contains a read-only check box.
    /// </summary>
    /// <value>
    /// <c>true</c> if the dialog box contains a read-only check box; otherwise, false. The default value
    /// is <c>false</c>.
    /// </value>
    [Browsable(true),
        Description("Displays the read-only check box in the file dialog."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowReadOnly { get => _profile.ShowReadOnly; set =>_profile.ShowReadOnly = value; }

    /// <summary>
    /// Gets or sets a value indicating whether to support multi dotted extensions.
    /// </summary>
    /// <value>
    ///   <c>true</c> to support multi dotted extensions in file names; otherwise, <c>false</c>.
    /// </value>
    [Browsable(true),
        Description("Supports file filters containing multiple dotted extensions."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool SupportMultiDottedExtensions { get => _profile.SupportMultiDottedExtensions; set =>_profile.SupportMultiDottedExtensions = value; }

    /// <summary>
    /// Gets or sets the text displayed in the file dialog title bar.
    /// </summary>
    /// <value>
    /// The title text, or <c>null</c> or an empty string to use the default title.
    /// </value>
    [Browsable(true),
        Description("Sets the title text displayed in the Open File dialog."),
     DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Title { get => _profile.Title; set =>_profile.Title = value; }

    /// <summary>
    /// Gets or sets the ellipsis text displayed by the button.
    /// </summary>
    /// <remarks>
    /// This property always displays <c>"..."</c>; assigned values are ignored.
    /// </remarks>
    /// <value>
    /// The string <c>"..."</c>.
    /// </value>
    [AllowNull]
    public override string Text
    {
        get => Ellipsis;
        set
        {
            base.Text = Ellipsis;
            Invalidate();
        }
    }
    #endregion

    #region Protected Method Overrides
    /// <summary>
    /// Raises the <see cref="E:System.Windows.Forms.Control.Click" /> event,
    /// and displays the Open File dialog.
    /// </summary>
    /// <param name="e">
    /// An <see cref="T:System.EventArgs" /> that contains the event data.
    /// </param>
    protected override void OnClick(EventArgs e)
    {
        if (_profile != null)
        {
            CommonDialogProvider.GetFileToOpen(_profile);
        }
        base.OnClick(e);
    }
    #endregion

    #region Private Methods / Functions
    /// <summary>
    /// Initializes the component.
    /// </summary>
    private void InitializeComponent()
    {
        Text = "...";
    }
    #endregion

}
