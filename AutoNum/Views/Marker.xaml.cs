using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using AutoNumber.Infrastructure;
using AutoNumber.ViewModels;

namespace AutoNumber.Views
{
    /// <summary>
    /// Interaction logic for Marker.xaml
    /// </summary>
    public partial class Marker : UserControl
    {
        public Marker(MarkerVM markerVM)
        {
            InitializeComponent();
            this.DataContext = markerVM;

            Canvas.SetLeft(this, 0);
            Canvas.SetTop(this, 0);

            // Number labels are draggable, name-table cells are not.
            SetDragLocked(markerVM is not MarkerLabel);

            markerVM.PropertyChanged += MarkerVM_PropertyChanged;
        }

        public double W
        {
            get { return (double)GetValue(WProperty); }
            set { SetValue(WProperty, value); }
        }
        public static readonly DependencyProperty WProperty =
            DependencyProperty.Register("W", typeof(double), typeof(Marker), new PropertyMetadata(0.0));

        public double H
        {
            get { return (double)GetValue(HProperty); }
            set { SetValue(HProperty, value); }
        }
        public static readonly DependencyProperty HProperty =
            DependencyProperty.Register("H", typeof(double), typeof(Marker), new PropertyMetadata(0.0));



        void SetDragLocked(bool locked)
        {
            // Without the handlers a drag on the marker reaches the ZoomBorder and pans the picture
            Cursor = locked ? null : Cursors.SizeAll;

            if (locked)
            {
                MarkerContent.PreviewMouseDown -= MarkerContent_PreviewMouseDown;
                MarkerContent.PreviewMouseMove -= MarkerContent_PreviewMouseMove;
                MarkerContent.PreviewMouseUp -= MarkerContent_PreviewMouseUp;
            }
            else
            {
                MarkerContent.PreviewMouseDown += MarkerContent_PreviewMouseDown;
                MarkerContent.PreviewMouseMove += MarkerContent_PreviewMouseMove;
                MarkerContent.PreviewMouseUp += MarkerContent_PreviewMouseUp;
            }
        }

        private void MarkerVM_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (sender is MarkerVM vm)
            {
                if (e.PropertyName == nameof(MarkerVM.IsLocked))
                {
                    SetDragLocked(vm.IsLocked);
                }
            }
        }

        #region Moving --------------------------------------------------

        Point? oldMousePosition;
        MainVM? dragMainVM;
        bool moved; // a plain click must not renumber

        private void MarkerContent_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            oldMousePosition = e.GetPosition(Parent as FrameworkElement);
            moved = false;
            dragMainVM = DataContext is MarkerLabel ? VisualTreeHelpers.FindAncestorDataContext<MainVM>(this) : null;

            MarkerContent.CaptureMouse();
            e.Handled = true;
        }

        private void MarkerContent_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (oldMousePosition != null && e.LeftButton == MouseButtonState.Pressed)
            {
                var newMousePosition = e.GetPosition(Parent as UIElement);

                var deltaMousePosition = newMousePosition - oldMousePosition.Value;
                oldMousePosition = newMousePosition;
                moved |= deltaMousePosition.Length > 0;

                // Ctrl moves everything together: the row boundaries first, so that no label,
                // the dragged one included, is found in another row on its way.
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control) && DataContext is MarkerLabel draggedLabel)
                {
                    dragMainVM?.LabelManager.ShiftRowBoundaries(deltaMousePosition.X, deltaMousePosition.Y);
                    MoveOtherLabels(draggedLabel, deltaMousePosition);
                }

                double curX = Canvas.GetLeft(this);
                double curY = Canvas.GetTop(this);

                Canvas.SetLeft(this, curX + deltaMousePosition.X);
                Canvas.SetTop(this, curY + deltaMousePosition.Y);
            }

            e.Handled = true;

        }

        private void MoveOtherLabels(MarkerLabel draggedLabel, Vector delta)
        {
            if (dragMainVM is not { } mainVM)
            {
                return;
            }

            foreach (var person in mainVM.PictureVM.Persons)
            {
                if (person.Label == draggedLabel)
                {
                    continue;
                }

                person.Label.X += delta.X;
                person.Label.Y += delta.Y;
            }
        }

        private void MarkerContent_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            oldMousePosition = null;
            dragMainVM = null;
            MarkerContent.ReleaseMouseCapture();

            if (moved && DataContext is MarkerLabel)
            {
                VisualTreeHelpers.FindAncestorDataContext<MainVM>(this)?.LabelManager.FinishMove();
            }

            moved = false;
            e.Handled = true;
        }

        #endregion
    }
}
