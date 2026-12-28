using System.IO;

namespace AutoNumber.Infrastructure;

/// <summary>
/// For batch processing, where nobody is there to answer: whatever would open a dialog fails
/// with an exception instead, whose message ends up in the result list.
/// </summary>
internal class SilentDialogService : IDialogService
{
    public string? ShowOpenFileDialog(FileDialogInfo info) => throw new NotSupportedException();

    public string[] ShowOpenFilesDialog(FileDialogInfo info) => throw new NotSupportedException();

    public string? ShowSaveFileDialog(FileDialogInfo info) => throw new NotSupportedException();

    public string? ShowFolderDialog(string title, string? initialDirectory) => throw new NotSupportedException();

    public void ShowError(string message) => throw new InvalidOperationException(message);

    public void ShowWarning(string message) => AppLog.Warn(message);

    public bool ShowSaveRetryDialog(string operationName, string filename, string details) =>
        throw new IOException($"{Path.GetFileName(filename)} konnte nicht gespeichert werden: {details}");
}
