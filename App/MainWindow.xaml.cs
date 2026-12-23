using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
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

        public MainWindow()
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

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void ProceedButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"「{_selectedProcess}」を選択しました。", "進む");
        }
    }
}
