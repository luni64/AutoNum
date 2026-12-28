using AutoNumber.ViewModels;
using MahApps.Metro.Controls;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shell;

namespace AutoNumber.Views;

/// <summary>Numbers several photos in one go. Runs in its own process, see BatchLauncher.</summary>
public partial class BatchWindow : MetroWindow
{
    private readonly BatchVM _vm;

    public BatchWindow(BatchVM vm)
    {
        InitializeComponent();
        DataContext = _vm = vm;
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(BatchVM.IsRunning))
            {
                Taskbar.ProgressState = vm.IsRunning ? TaskbarItemProgressState.Normal : TaskbarItemProgressState.None;
            }

            // Don't scroll away from a line the user is looking at
            if (e.PropertyName == nameof(BatchVM.CurrentItem) && vm.CurrentItem is not null && !ItemList.IsMouseOver)
            {
                ItemList.ScrollIntoView(vm.CurrentItem);
            }
        };
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (_vm.IsRunning)
        {
            // Closing has to wait for the current photo, otherwise half a file could be left behind
            e.Cancel = true;
            if (!_closeWhenDone && MessageBox.Show(this, "Es werden noch Bilder nummeriert. Abbrechen und das Fenster schließen?",
                "Mehrere Bilder nummerieren", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes)
            {
                CloseWhenDone();
            }
        }

        base.OnClosing(e);
    }

    private void CloseWhenDone()
    {
        _closeWhenDone = true;
        if (!_vm.IsRunning) // finished while the question was open
        {
            Dispatcher.BeginInvoke(Close);
            return;
        }

        _vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(BatchVM.IsRunning) && !_vm.IsRunning)
            {
                Dispatcher.BeginInvoke(Close);
            }
        };
        _vm.Cancel();
    }

    // Preview events, because text boxes would otherwise reject files dragged over them
    private void Window_PreviewDragOver(object sender, DragEventArgs e)
    {
        e.Effects = !_vm.IsRunning && e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void Window_PreviewDrop(object sender, DragEventArgs e)
    {
        e.Handled = true;
        if (e.Data.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } paths)
        {
            _vm.SetPaths(paths);
        }
    }

    private void ItemList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source && ItemsControl.ContainerFromElement(ItemList, source) is ListViewItem line)
        {
            _vm.OpenItemCommand.Execute(line.DataContext);
        }
    }

    private bool _closeWhenDone;
}
