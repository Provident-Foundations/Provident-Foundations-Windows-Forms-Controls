using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Win32;
using Provident.Foundations.Constants;
using Provident.Foundations.WinForms.Properties;
using System.Globalization;

namespace Provident.Foundations.WinForms.Shell;

/// <summary>
/// Provides static methods and functions for getting information about a file.
/// </summary>
public static class FileShellInfo
{
    #region Static Logging Mechanism
    /// <summary>
    /// The static logging instance.
    /// </summary>
    private static ILogger _logger = NullLogger.Instance;

    /// <summary>
    /// Initializes the logger for the <see cref="FileShellInfo"/> class.
    /// </summary>
    /// <param name="loggerFactory">
    /// The <see cref="ILoggerFactory"/> provided by the caller.  This is an optional parameter
    /// that may be ignored if logging is not used.
    /// </param>
    public static void InitializeLogger(ILoggerFactory? loggerFactory) =>
        _logger = loggerFactory?.CreateLogger(typeof(FileShellInfo).FullName!)
                 ?? NullLogger.Instance;

    /// <summary>
    /// The static file type cahce data.
    /// </summary>
    private static readonly Dictionary<string, string> _fileTypeCache = new(StringComparer.OrdinalIgnoreCase);
    #endregion


    #region Public Methods / Functions
    /// <summary>
    /// Gets the file type description.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the name of the file.
    /// </param>
    /// <returns>
    /// A string containing the file type description, if successful; otherwise,
    /// returns <b>null</b>.
    /// </returns>
    public static string? GetFileTypeDescription(string fileName)
    {
        // Extract the file extension.
        string fileExtension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(fileExtension))
        {
            return FoundationConstants.FileDescGeneric;
        }
        if (_fileTypeCache.TryGetValue(fileExtension, out string? cached))
        {
            return cached;
        }

        // Read the sub-key value for the file extension.
        string? keyValue = ReadSubKeyForFileExtension(fileExtension);

        // Open and read the value of the specified sub-key.
        return ResolveFileTypeDescription(fileExtension) ??
            FoundationConstants.FileDescGeneric;
    }

    /// <summary>
    /// Provides a function for formatting the size of a file in bytes.
    /// </summary>
    /// <param name="originalSize">
    /// A <see cref="long"/> value indicating the file size, in bytes.</param>
    /// <returns>
    /// A string containing the formatted result.
    /// </returns>
    public static string FormatFileSize(long originalSize)
    {
        if (originalSize < 1024L)
        {
            return string.Format(CultureInfo.CurrentCulture, Resources.FileSizeBytes, originalSize);
        }

        if (originalSize < 1048576L)
        {
            return string.Format(CultureInfo.CurrentCulture, Resources.FileSizeKilobytes, originalSize / 1024f);
        }

        return string.Format(CultureInfo.CurrentCulture, Resources.FileSizeMegabytes, originalSize / 1048576f);
    }
    /// <summary>
    /// Gets the related application.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the the name of the file.
    /// </param>
    /// <returns>
    /// A string containing the name of the application that is used with the file.
    /// </returns>
    public static string? GetRelatedApplication(string? fileName)
    {
        string? appName = string.Empty;

        // Extract the file extension.
        string? fileExtension = Path.GetExtension(fileName);

        // Read the sub-key value for the file extension.
        if (fileExtension != null)
        {
            string? subKey = ReadSubKeyForFileExtension(fileExtension);

            // Read the sub key to find the application.
            if (!string.IsNullOrEmpty(subKey))
            {
                // Try the edit sub key.
                RegistryKey? registryKey = OpenSubKey(subKey + FoundationConstants.RegSubKeyNameEdit);
                if (registryKey != null)
                {
                    // Read the value.
                    appName = ReadRegistryKeyValue(registryKey);
                    registryKey.Close();
                    registryKey.Dispose();
                }
                else
                {
                    // If that did not work, try the open sub key.
                    RegistryKey? subRegistryKey = OpenSubKey(subKey + FoundationConstants.RegSubKeyNameOpen);
                    if (subRegistryKey != null)
                    {
                        // Read the value.
                        appName = ReadRegistryKeyValue(subRegistryKey);
                        subRegistryKey.Close();
                        subRegistryKey.Dispose();
                    }
                }
            }

            // Remove the extraneous items from the application name.
            if (!string.IsNullOrEmpty(appName))
                appName = CleanUpFileName(appName);
        }
        return appName;
    }
    /// <summary>
    /// Gets the location of the icon to use for the file.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the the name of the file.
    /// </param>
    /// <returns>
    /// A string containing the location of the file that specifies the icon used to
    /// represent the file.
    /// </returns>
    public static string? GetRelatedIconStore(string fileName)
    {
        // Extract the file extension.
        string fileExtension = Path.GetExtension(fileName);

        // Read the sub-key value for the file extension.
        string? subKey = ReadSubKeyForFileExtension(fileExtension);
        string? iconProviderLocation = string.Empty;

        if (!string.IsNullOrEmpty(subKey))
        {
            RegistryKey? registryKey = OpenSubKey(subKey + FoundationConstants.RegSubKeyNameDefaultIcon);
            if (registryKey != null)
            {
                iconProviderLocation = (string)registryKey.GetValue(string.Empty, string.Empty);
                registryKey.Close();
                registryKey.Dispose();
            }
        }

        if (!string.IsNullOrEmpty(iconProviderLocation))
            iconProviderLocation = CleanUpFileName(iconProviderLocation);

        return iconProviderLocation;
    }

    #endregion

    #region Private Static Methods / Functions
    /// <summary>
    /// Reads the registry sub key for the specified file extension.
    /// </summary>
    /// <param name="fileExtension">
    /// A string containing the file extension.
    /// </param>
    /// <returns>
    /// A string containing the value of the registry sub-key, if present.
    /// </returns>
    private static string? ReadSubKeyForFileExtension(string fileExtension)
    {
        string? keyValue = null;
        // Find the correct registry key value to read.
        RegistryKey? registryKey = OpenSubKey(fileExtension);
        if (registryKey != null)
        {
            keyValue = ReadRegistryKeyValue(registryKey);
            registryKey.Close();
            registryKey.Dispose();
        }

        return keyValue;
    }
    /// <summary>
    /// Opens the registry sub key.
    /// </summary>
    /// <param name="pathToOpen">
    /// A string specifying the path to open.
    /// </param>
    /// <returns>
    /// The opened <see cref="RegistryKey"/> instance if successful;
    /// otherwise, returns <b>null</b>.
    /// </returns>
    private static RegistryKey? OpenSubKey(string pathToOpen)
    {
        RegistryKey? registryKey = null;
        try
        {
            registryKey = Registry.ClassesRoot.OpenSubKey(pathToOpen);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not open the requested Registry Key: {PathToOpen}", pathToOpen);
        }

        return registryKey;
    }
    /// <summary>
    /// Reads the default value from the provided registry key.
    /// </summary>
    /// <param name="registryKey">
    /// The <see cref="RegistryKey"/> instance to read the default value from.
    /// </param>
    /// <returns>
    /// A string containing the default value, or <b>null</b> if the operation fails.
    /// </returns>
    private static string? ReadRegistryKeyValue(RegistryKey? registryKey)
    {
        string? keyValue = null;

        if (registryKey != null)
        {
            try
            {
                keyValue = (string)registryKey.GetValue(string.Empty, string.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not read the requested Registry Key: {KeyName}", registryKey.Name);
            }
        }

        return keyValue;
    }

    /// <summary>
    /// Cleans up the file name.
    /// </summary>
    /// <param name="fileName">
    /// A string containing the raw file name data.
    /// </param>
    /// <returns>
    /// The file name with extra characters removed.
    /// </returns>
    private static string? CleanUpFileName(string? fileName)
    {
        if (!string.IsNullOrEmpty(fileName))
        {
            int index = fileName.IndexOf(CharacterConstants.Backslash, StringComparison.InvariantCultureIgnoreCase);
            if (index > -1)
            {
                index = fileName.IndexOf(CharacterConstants.Backslash, index + 1, StringComparison.InvariantCultureIgnoreCase);
                fileName = fileName[..(index + 1)];
            }

            do
            {
                index = fileName.LastIndexOf(CharacterConstants.PercentSign, StringComparison.InvariantCultureIgnoreCase);
                if (index > -1)
                {
                    fileName = fileName[..index];
                }
            } while (index > -1);

            fileName = fileName.Replace(CharacterConstants.Backslash, string.Empty);
        }

        return fileName;
    }
    /// <summary>
    /// Reads the registry vlaue to find the description for the file type.f
    /// </summary>
    /// <param name="fileExtension"></param>
    /// <returns></returns>
    private static string? ResolveFileTypeDescription(string fileExtension)
    {
        // Read the sub-key value for the file extension.
        string? keyValue = ReadSubKeyForFileExtension(fileExtension);

        // Open and read the value of the specified sub-key.
        string? description = null;
        if (!string.IsNullOrEmpty(keyValue))
        {
            RegistryKey? registryKey = OpenSubKey(keyValue);
            if (registryKey != null)
            {
                description = ReadRegistryKeyValue(registryKey);
                registryKey.Close();
                registryKey.Dispose();
            }
        }
        return description;
    }
    #endregion
}

