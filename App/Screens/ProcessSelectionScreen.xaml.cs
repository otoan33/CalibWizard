using System.Windows;
using System.Windows.Controls;
using App.Core;

namespace App.Screens;

public partial class ProcessSelectionScreen : UserControl
{
    public event EventHandler<ProcessType>? ProcessSelected;

    public ProcessSelectionScreen()
    {
        InitializeComponent();

        foreach (var process in ProcessCatalog.All)
        {
            ProcessListBox.Items.Add(new ListBoxItem { Content = process.DisplayName, Tag = process.Type });
        }
    }

    private void ProcessListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        StartButton.IsEnabled = ProcessListBox.SelectedItem != null;
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProcessListBox.SelectedItem is ListBoxItem { Tag: ProcessType type })
        {
            ProcessSelected?.Invoke(this, type);
        }
    }
}
