using System.IO;

namespace AutoNumber.ViewModels;

/// <summary>One line of the batch window's list.</summary>
public class BatchItemVM(BatchFile file) : BaseViewModel
{
    public BatchFile File { get; } = file;

    public string Name => Path.Combine(File.RelativeFolder, Path.GetFileName(File.Path));

    public BatchResult Result
    {
        get => _result;
        set
        {
            SetProperty(ref _result, value);
            OnPropertyChanged(nameof(Status));
            OnPropertyChanged(nameof(StatusText));
        }
    }

    public BatchStatus Status => Result.Status;

    public string StatusText => Result.Status switch
    {
        BatchStatus.Running => "wird bearbeitet…",
        BatchStatus.Numbered => PersonsText,
        BatchStatus.NoFaces => "keine Gesichter gefunden",
        BatchStatus.AlreadyNumbered => $"bereits nummeriert, {PersonsText}",
        BatchStatus.Skipped => "PDF stammt nicht von AutoNumber",
        BatchStatus.Failed => $"Fehler: {Result.Error}",
        _ => string.Empty
    };

    private string PersonsText => Result.PersonCount == 1 ? "1 Person" : $"{Result.PersonCount} Personen";

    private BatchResult _result = new(BatchStatus.Waiting);
}
