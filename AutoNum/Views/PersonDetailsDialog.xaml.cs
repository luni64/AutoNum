using AutoNumber.ViewModels;
using MahApps.Metro.Controls;
using System.Windows;

namespace AutoNumber.Views;

public partial class PersonDetailsDialog : MetroWindow
{
    public PersonDetailsDialog(Person person)
    {
        InitializeComponent();
        DataContext = person;
        Title = $"Angaben zu Nr. {person.Label.Number}";

        // The number of the person being edited is highlighted in the picture
        person.IsSelected = true;

        // The name is usually there already, so typing starts at the first detail
        Loaded += (_, _) => BirthDateTextBox.Focus();
        Closed += (_, _) => person.IsSelected = false;
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
