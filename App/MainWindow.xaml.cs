using System.Windows;
using System.Windows.Input;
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

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void ShowSelectionScreen()
        {
            var screen = new ProcessSelectionScreen();
            screen.ProcessSelected += (_, name) =>
            {
                if (name == "ツール測定")
                {
                    ShowToolMeasurementConditionScreen();
                }
                else if (name == "ロボット座標測定")
                {
                    ShowRobotCoordinateMeasurementConditionScreen();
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
            screen.NextRequested += (_, conditions) => ShowToolMeasurementMeasuringScreen(conditions);
            ScreenHost.Content = screen;
        }

        private void ShowToolMeasurementMeasuringScreen(ToolMeasurementConditions conditions)
        {
            var screen = new ToolMeasurementMeasuringScreen(conditions);
            screen.NextRequested += (_, measuredConditions) => ShowToolMeasurementResultScreen(measuredConditions);
            ScreenHost.Content = screen;
        }

        private void ShowToolMeasurementResultScreen(ToolMeasurementConditions conditions)
        {
            var screen = new ToolMeasurementResultScreen(conditions);
            screen.ApplyRequested += (_, _) => MessageBox.Show("適用しました。", "適用");
            screen.FinishRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }

        private void ShowRobotCoordinateMeasurementConditionScreen()
        {
            var screen = new RobotCoordinateMeasurementConditionScreen();
            screen.BackRequested += (_, _) => ShowSelectionScreen();
            screen.NextRequested += (_, _) => ShowRobotCoordinateMeasurementMeasuringScreen();
            ScreenHost.Content = screen;
        }

        private void ShowRobotCoordinateMeasurementMeasuringScreen()
        {
            var screen = new RobotCoordinateMeasurementMeasuringScreen();
            screen.NextRequested += (_, _) => ShowRobotCoordinateMeasurementResultScreen();
            ScreenHost.Content = screen;
        }

        private void ShowRobotCoordinateMeasurementResultScreen()
        {
            var screen = new RobotCoordinateMeasurementResultScreen();
            screen.ApplyRequested += (_, _) => MessageBox.Show("適用しました。", "適用");
            screen.FinishRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }
    }
}
