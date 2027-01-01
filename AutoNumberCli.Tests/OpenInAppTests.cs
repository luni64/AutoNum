using System.IO;
using AutoNumber.Cli;
using Xunit;

namespace AutoNumberCli.Tests;

/// <summary>
/// A picture that is open in the AutoNumber app must not be changed: the app would overwrite the
/// change with its next save. The app's window titles are replaced by a list here, so the tests
/// run without the app.
/// </summary>
public sealed class OpenInAppTests : IDisposable
{
    private readonly Func<IReadOnlyList<string>> realTitles = HeadlessEditor.AppWindowTitles;
    private readonly string folder = Directory.CreateTempSubdirectory("autonum-test").FullName;

    public void Dispose()
    {
        HeadlessEditor.AppWindowTitles = realTitles;
        Directory.Delete(folder, recursive: true);
    }

    private static void appShows(params string[] titles) => HeadlessEditor.AppWindowTitles = () => titles;

    [Fact]
    public void FileInTheTitleOfAnAppWindowCountsAsOpen()
    {
        appShows("AutoNumber V3.0.0", "AutoNumber V3.0.0  —  Familie_num.jpg");

        Assert.Equal("AutoNumber V3.0.0  —  Familie_num.jpg", HeadlessEditor.openInApp(@"C:\Bilder\Familie_num.jpg"));
        Assert.Equal("AutoNumber V3.0.0  —  Familie_num.jpg", HeadlessEditor.openInApp(@"C:\Bilder\FAMILIE_NUM.JPG"));
    }

    [Fact]
    public void OtherFilesAreNotOpen()
    {
        appShows("AutoNumber V3.0.0  —  Familie_num.jpg");

        Assert.Null(HeadlessEditor.openInApp(@"C:\Bilder\Hochzeit_num.jpg"));
        Assert.Null(HeadlessEditor.openInApp(@"C:\Bilder\Familie_num.pdf"));
        // A name that is only the end of the open file's name
        Assert.Null(HeadlessEditor.openInApp(@"C:\Bilder\milie_num.jpg"));
    }

    [Fact]
    public void NothingIsOpenWithoutAPictureInTheApp()
    {
        appShows("AutoNumber V3.0.0");
        Assert.Null(HeadlessEditor.openInApp(@"C:\Bilder\Familie_num.jpg"));

        appShows();
        Assert.Null(HeadlessEditor.openInApp(@"C:\Bilder\Familie_num.jpg"));
    }

    [Fact]
    public void PreviewWarnsAboutAnOpenFile()
    {
        appShows("AutoNumber V3.0.0  —  Familie_num.jpg");

        Assert.Contains("open in AutoNumber", HeadlessEditor.openWarning(@"C:\Bilder\Familie_num.jpg"));
        Assert.Null(HeadlessEditor.openWarning(@"C:\Bilder\Hochzeit_num.jpg"));
    }

    [Fact]
    public async Task WritingAnOpenFileIsRefusedAndLeavesEverythingAsItWas()
    {
        var file = Path.Combine(folder, "Familie_num.jpg");
        byte[] before = [1, 2, 3, 4];
        File.WriteAllBytes(file, before);
        appShows("AutoNumber V3.0.0  —  Familie_num.jpg");
        bool changed = false, checkedAfter = false;

        var refusal = await Assert.ThrowsAsync<IOException>(() => HeadlessEditor.write(file, _ => changed = true, () => checkedAfter = true));

        Assert.Contains("open in AutoNumber", refusal.Message);
        Assert.False(changed);
        Assert.False(checkedAfter);
        Assert.Equal(before, File.ReadAllBytes(file));
        // Not even a backup: the refusal comes before anything is touched
        Assert.False(Directory.Exists(Path.Combine(folder, HeadlessEditor.BackupFolderName)));
    }
}
