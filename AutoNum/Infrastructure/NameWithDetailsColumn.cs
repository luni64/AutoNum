using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace AutoNumber.Infrastructure;

/// <summary>
/// The name column of the names table: shows a second, smaller line under the name
/// (<see cref="DetailsBinding"/>) while the cell is not being edited. Editing is that of an
/// ordinary text column — typing starts it, Tab and Enter move on — because only the display
/// element is replaced.
/// </summary>
public class NameWithDetailsColumn : DataGridTextColumn
{
    /// <summary>Text of the second line; the line takes no room while it is empty.</summary>
    public BindingBase? DetailsBinding { get; set; }

    protected override FrameworkElement GenerateElement(DataGridCell cell, object dataItem)
    {
        var name = base.GenerateElement(cell, dataItem);
        if (DetailsBinding is null)
        {
            return name;
        }

        var hideWhenEmpty = new Trigger { Property = TextBlock.TextProperty, Value = string.Empty };
        hideWhenEmpty.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Collapsed));
        var detailsStyle = new Style(typeof(TextBlock));
        detailsStyle.Triggers.Add(hideWhenEmpty);

        // Same colour as the name (also in a selected row), only smaller and lighter
        var details = new TextBlock
        {
            FontSize = 11,
            Opacity = 0.65,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(name.Margin.Left, 0, name.Margin.Right, 3),
            Style = detailsStyle,
        };
        details.SetBinding(TextBlock.TextProperty, DetailsBinding);

        var panel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        panel.Children.Add(name);
        panel.Children.Add(details);
        return panel;
    }
}
