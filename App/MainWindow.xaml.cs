using System.Windows;
using App.Screens;

namespace App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowSelectionScreen();
        }

        private void ShowSelectionScreen()
        {
            var screen = new ProcessSelectionScreen();
            screen.ProcessSelected += (_, name) =>
            {
                if (name == "ツール測定")
                {
                    ShowToolMeasurementConditionScreen();
                }
                else
                {
                    MessageBox.Show($"「{name}」を選択しました。", "進む");
                }
            };
            ScreenHost.Content = screen;
        }

        private void ShowToolMeasurementConditionScreen()
        {
            var screen = new ToolMeasurementConditionScreen();
            screen.BackRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }
    }
}
