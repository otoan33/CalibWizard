using System.Windows;
using System.Windows.Controls;
using App.Core;

namespace App.Screens;

public partial class ProcessSelectionScreen : UserControl
{
    private ProcessType? _selected;

    public event EventHandler<ProcessType>? ProcessSelected;

    public ProcessSelectionScreen()
    {
        InitializeComponent();

        foreach (var process in ProcessCatalog.All)
        {
            var radio = new RadioButton
            {
                Style = (Style)FindResource("CardRadio"),
                GroupName = "Process",
                Tag = process.Type,
                Margin = new Thickness(0, 0, 12, 12),
                Content = new TextBlock
                {
                    Text = process.DisplayName,
                    FontSize = 15,
                    FontWeight = FontWeights.SemiBold,
                    TextWrapping = TextWrapping.Wrap
                }
            };
            radio.Checked += ProcessRadio_Checked;
            ProcessGrid.Children.Add(radio);
        }
    }

    private void ProcessRadio_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is RadioButton { Tag: ProcessType type })
        {
            _selected = type;
            StartButton.IsEnabled = true;
        }
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is { } type)
        {
            ProcessSelected?.Invoke(this, type);
        }
    }
}
