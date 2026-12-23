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
                else if (name == "減速機うねり測定")
                {
                    ShowReducerRippleMeasurementConditionScreen();
                }
                else if (name == "機構誤差測定")
                {
                    ShowGeometryErrorMeasurementConditionScreen();
                }
                else if (name == "位置精度効果測定")
                {
                    ShowPositionAccuracyMeasurementConditionScreen();
                }
                else if (name == "軌跡精度効果測定")
                {
                    ShowTrajectoryAccuracyMeasurementConditionScreen();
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
            screen.NextRequested += (_, conditions) => ShowRobotCoordinateMeasurementMeasuringScreen(conditions);
            ScreenHost.Content = screen;
        }

        private void ShowRobotCoordinateMeasurementMeasuringScreen(RobotCoordinateMeasurementConditions conditions)
        {
            var screen = new RobotCoordinateMeasurementMeasuringScreen(conditions);
            screen.NextRequested += (_, measuredConditions) => ShowRobotCoordinateMeasurementResultScreen(measuredConditions);
            ScreenHost.Content = screen;
        }

        private void ShowRobotCoordinateMeasurementResultScreen(RobotCoordinateMeasurementConditions conditions)
        {
            var screen = new RobotCoordinateMeasurementResultScreen(conditions);
            screen.ApplyRequested += (_, _) => MessageBox.Show("適用しました。", "適用");
            screen.FinishRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }

        private void ShowReducerRippleMeasurementConditionScreen()
        {
            var screen = new ReducerRippleMeasurementConditionScreen();
            screen.BackRequested += (_, _) => ShowSelectionScreen();
            screen.NextRequested += (_, _) => ShowReducerRippleMeasurementMeasuringScreen();
            ScreenHost.Content = screen;
        }

        private void ShowReducerRippleMeasurementMeasuringScreen()
        {
            var screen = new ReducerRippleMeasurementMeasuringScreen();
            screen.NextRequested += (_, _) => ShowReducerRippleMeasurementResultScreen();
            ScreenHost.Content = screen;
        }

        private void ShowReducerRippleMeasurementResultScreen()
        {
            var screen = new ReducerRippleMeasurementResultScreen();
            screen.ApplyRequested += (_, _) => MessageBox.Show("適用しました。", "適用");
            screen.FinishRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }

        private void ShowGeometryErrorMeasurementConditionScreen()
        {
            var screen = new GeometryErrorMeasurementConditionScreen();
            screen.BackRequested += (_, _) => ShowSelectionScreen();
            screen.NextRequested += (_, _) => ShowGeometryErrorMeasurementMeasuringScreen();
            ScreenHost.Content = screen;
        }

        private void ShowGeometryErrorMeasurementMeasuringScreen()
        {
            var screen = new GeometryErrorMeasurementMeasuringScreen();
            screen.NextRequested += (_, _) => ShowGeometryErrorMeasurementResultScreen();
            ScreenHost.Content = screen;
        }

        private void ShowGeometryErrorMeasurementResultScreen()
        {
            var screen = new GeometryErrorMeasurementResultScreen();
            screen.ApplyRequested += (_, _) => MessageBox.Show("適用しました。", "適用");
            screen.FinishRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }

        private void ShowPositionAccuracyMeasurementConditionScreen()
        {
            var screen = new PositionAccuracyMeasurementConditionScreen();
            screen.BackRequested += (_, _) => ShowSelectionScreen();
            screen.NextRequested += (_, _) => ShowPositionAccuracyMeasurementMeasuringScreen();
            ScreenHost.Content = screen;
        }

        private void ShowPositionAccuracyMeasurementMeasuringScreen()
        {
            var screen = new PositionAccuracyMeasurementMeasuringScreen();
            screen.NextRequested += (_, _) => ShowPositionAccuracyMeasurementResultScreen();
            ScreenHost.Content = screen;
        }

        private void ShowPositionAccuracyMeasurementResultScreen()
        {
            var screen = new PositionAccuracyMeasurementResultScreen();
            screen.ApplyRequested += (_, _) => MessageBox.Show("適用しました。", "適用");
            screen.FinishRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }

        private void ShowTrajectoryAccuracyMeasurementConditionScreen()
        {
            var screen = new TrajectoryAccuracyMeasurementConditionScreen();
            screen.BackRequested += (_, _) => ShowSelectionScreen();
            screen.NextRequested += (_, _) => ShowTrajectoryAccuracyMeasurementMeasuringScreen();
            ScreenHost.Content = screen;
        }

        private void ShowTrajectoryAccuracyMeasurementMeasuringScreen()
        {
            var screen = new TrajectoryAccuracyMeasurementMeasuringScreen();
            screen.NextRequested += (_, _) => ShowTrajectoryAccuracyMeasurementResultScreen();
            ScreenHost.Content = screen;
        }

        private void ShowTrajectoryAccuracyMeasurementResultScreen()
        {
            var screen = new TrajectoryAccuracyMeasurementResultScreen();
            screen.ApplyRequested += (_, _) => MessageBox.Show("適用しました。", "適用");
            screen.FinishRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }
    }
}
