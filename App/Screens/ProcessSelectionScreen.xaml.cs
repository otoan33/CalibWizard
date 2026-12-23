using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class ProcessSelectionScreen : UserControl
    {
        private static readonly string[] ProcessNames =
        {
            "ツール測定",
            "ロボット座標測定",
            "減速機うねり測定",
            "機構誤差測定",
            "位置精度効果測定",
            "軌跡精度効果測定",
        };

        private string? _selectedProcess;

        public event EventHandler<string>? ProcessSelected;

        public ProcessSelectionScreen()
        {
            InitializeComponent();

            foreach (var name in ProcessNames)
            {
                var radio = new RadioButton
                {
                    Style = (Style)FindResource("CardRadio"),
                    GroupName = "Process",
                    Tag = name,
                    Margin = new Thickness(0, 0, 12, 12),
                    Content = new TextBlock
                    {
                        Text = name,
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
            if (sender is RadioButton { Tag: string name })
            {
                _selectedProcess = name;
                ProceedButton.IsEnabled = true;
            }
        }

        private void ProceedButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProcess is { } name)
            {
                ProcessSelected?.Invoke(this, name);
            }
        }
    }
}
