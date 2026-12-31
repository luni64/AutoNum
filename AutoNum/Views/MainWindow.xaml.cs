using MahApps.Metro.Controls;
using AutoNumber.ViewModels;
using AutoNumber.Views;
using AutoNumber.Infrastructure;
using System.IO;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace AutoNumber
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        public static RoutedUICommand OpenFormatDialogCommand { get; } = new(nameof(OpenFormatDialogCommand), nameof(OpenFormatDialogCommand), typeof(MainWindow));
        public static RoutedUICommand OpenPersonDetailsCommand { get; } = new(nameof(OpenPersonDetailsCommand), nameof(OpenPersonDetailsCommand), typeof(MainWindow));

        public MainWindow(MainVM mainVM)
        {
            InitializeComponent();
            this.DataContext = mainVM;
        }

        private void Border_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if(DataContext is MainVM mainVM)
            {
                mainVM.PictureVM.CanvasSize = new System.Drawing.Size((int)e.NewSize.Width, (int)e.NewSize.Height);
            }
        }

        // Preview events, because text boxes would otherwise reject files dragged over them
        private void Window_PreviewDragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string[] paths)
            {
                e.Effects = CanDrop(paths) ? DragDropEffects.Copy : DragDropEffects.None;
                e.Handled = true;
            }
        }

        private bool CanDrop(string[] paths) =>
            !IsAnyDialogOpen && (FileManager.CanOpen(paths) || BatchInput.CanProcess(paths));

        // Only reached by what neither is a file nor accepted by a text box
        private void Window_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = DragDropEffects.None;
            e.Handled = true;
        }

        private void Window_PreviewDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is not string[] paths)
            {
                return;
            }

            e.Handled = true;
            if (DataContext is MainVM mainVM && CanDrop(paths))
            {
                if (!FileManager.CanOpen(paths))
                {
                    StartBatch(paths);
                    return;
                }

                Activate();
                // Explorer is blocked until this handler returns, so open afterwards
                Dispatcher.BeginInvoke(() => mainVM.FileManager.OpenPathsAsync(paths));
            }
        }

        private void OpenBatch_Click(object sender, RoutedEventArgs e) => StartBatch([]);

        private void StartBatch(string[] paths)
        {
            try
            {
                BatchLauncher.Start(paths);
            }
            catch (Exception ex)
            {
                AppLog.Error("Could not start the batch window", ex);
                MessageBox.Show(this, $"Das Fenster für mehrere Bilder konnte nicht geöffnet werden:\n\n{ex.Message}", "Mehrere Bilder nummerieren", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OpenSettings_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not MainVM mainVM)
            {
                return;
            }

            var settingsWindow = new SettingsWindow(mainVM.SettingsManager, mainVM)
            {
                Owner = this
            };
            settingsWindow.ShowDialog();
        }

        private void ExportMetadata_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not MainVM mainVM)
            {
                return;
            }

            var exportedFile = mainVM.FileManager.ExportMetadataNow();
            if (!string.IsNullOrEmpty(exportedFile))
            {
                MessageBox.Show(this, $"Datei wurde exportiert:\n\n{exportedFile}", "Export erfolgreich", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void OpenManual_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://autonumber.niggl-schlagbauer.de/")
                {
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                AppLog.Error("Could not open the manual link in the browser", ex);
            }
        }

        private void OpenLog_Click(object sender, RoutedEventArgs e)
        {
            var path = AppLog.LogPath;
            if (!File.Exists(path))
            {
                MessageBox.Show(this, $"Es gibt noch keine Protokolldatei unter:\n{path}", "Protokolldatei", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                AppLog.Error($"Could not open the log file '{path}'", ex);
                MessageBox.Show(this, $"Die Protokolldatei konnte nicht geöffnet werden:\n{path}\n\n{ex.Message}", "Protokolldatei", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ZoomToFit_Click(object sender, RoutedEventArgs e)
        {
            PictureDisplayControl.ZoomToFit();
        }

        private void ZoomToImage_Click(object sender, RoutedEventArgs e)
        {
            PictureDisplayControl.ZoomToImage();
        }

        private void OpenFormatDialog_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = e.Parameter is LabelManager or TitleManager or ImageInfoManager or ImageIdManager or NameManager;
        }

        private void OpenFormatDialog_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            TextFormatDialog? dialog = e.Parameter switch
            {
                LabelManager manager => new TextFormatDialog(manager, "Etiketten formatieren", nameof(LabelManager.FontColor), nameof(LabelManager.BackgroundColor), nameof(LabelManager.LabelScale)),
                TitleManager manager => new TextFormatDialog(manager, "Überschrift formatieren", nameof(TitleManager.FontColor), nameof(TitleManager.BackgroundColor), nameof(TitleManager.FontScale)),
                ImageInfoManager manager => new TextFormatDialog(manager, "Bildinformation formatieren", nameof(ImageInfoManager.FontColor), nameof(ImageInfoManager.BackgroundColor), nameof(ImageInfoManager.FontScale)),
                ImageIdManager manager => new TextFormatDialog(manager, "Bild-ID formatieren", nameof(ImageIdManager.FontColor), nameof(ImageIdManager.BackgroundColor), nameof(ImageIdManager.FontScale)),
                NameManager manager => new TextFormatDialog(manager, "Namensliste formatieren", nameof(NameManager.FontColor), nameof(NameManager.BackgroundColor), nameof(NameManager.FontScale)),
                _ => null
            };

            if (dialog is null)
            {
                return;
            }

            dialog.Owner = this;
            dialog.ShowDialog();
        }

        private void OpenPersonDetails_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = e.Parameter is Person;
        }

        private void OpenPersonDetails_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Parameter is not Person person)
            {
                return;
            }

            // The button takes no focus, so a name still being typed in the table would not be
            // committed yet and the dialog would show the old one. The text box is written back
            // directly: clicking the button cell makes it the grid's current cell, and CommitEdit
            // alone then no longer reaches the cell that is being edited.
            (Keyboard.FocusedElement as System.Windows.Controls.TextBox)?
                .GetBindingExpression(System.Windows.Controls.TextBox.TextProperty)?.UpdateSource();
            for (var element = e.OriginalSource as DependencyObject; element is not null; element = System.Windows.Media.VisualTreeHelper.GetParent(element))
            {
                if (element is System.Windows.Controls.DataGrid grid)
                {
                    grid.CommitEdit();
                    break;
                }
            }

            var dialog = new PersonDetailsDialog(person)
            {
                Owner = this
            };
            dialog.ShowDialog();
        }
    }
}
