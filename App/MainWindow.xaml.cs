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
            // 起動した時点でユーザーが編集できるように、ひな形を用意しておく。
            DefaultConditions.EnsureFileExists();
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
            var sessionFolder = SessionStorage.CreateSession("ツール測定");
            SessionStorage.SaveConditions(sessionFolder, conditions);

            var screen = new ToolMeasurementMeasuringScreen(sessionFolder, conditions);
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
            var sessionFolder = SessionStorage.CreateSession("ロボット座標測定");
            SessionStorage.SaveConditions(sessionFolder, conditions);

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
            screen.NextRequested += (_, conditions) => ShowReducerRippleMeasurementMeasuringScreen(conditions);
            ScreenHost.Content = screen;
        }

        private void ShowReducerRippleMeasurementMeasuringScreen(ReducerRippleMeasurementConditions conditions)
        {
            var sessionFolder = SessionStorage.CreateSession("減速機うねり測定");
            SessionStorage.SaveConditions(sessionFolder, conditions);

            var screen = new ReducerRippleMeasurementMeasuringScreen(conditions);
            screen.NextRequested += (_, measuredConditions) => ShowReducerRippleMeasurementResultScreen(measuredConditions);
            ScreenHost.Content = screen;
        }

        private void ShowReducerRippleMeasurementResultScreen(ReducerRippleMeasurementConditions conditions)
        {
            var screen = new ReducerRippleMeasurementResultScreen(conditions);
            screen.ApplyRequested += (_, _) => MessageBox.Show("適用しました。", "適用");
            screen.FinishRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }

        private void ShowGeometryErrorMeasurementConditionScreen()
        {
            var screen = new GeometryErrorMeasurementConditionScreen();
            screen.BackRequested += (_, _) => ShowSelectionScreen();
            screen.NextRequested += (_, conditions) => ShowGeometryErrorMeasurementMeasuringScreen(conditions);
            ScreenHost.Content = screen;
        }

        private void ShowGeometryErrorMeasurementMeasuringScreen(GeometryErrorMeasurementConditions conditions)
        {
            var sessionFolder = SessionStorage.CreateSession("機構誤差測定");
            SessionStorage.SaveConditions(sessionFolder, conditions);

            var screen = new GeometryErrorMeasurementMeasuringScreen(conditions);
            screen.NextRequested += (_, measuredConditions) => ShowGeometryErrorMeasurementResultScreen(measuredConditions);
            ScreenHost.Content = screen;
        }

        private void ShowGeometryErrorMeasurementResultScreen(GeometryErrorMeasurementConditions conditions)
        {
            var screen = new GeometryErrorMeasurementResultScreen(conditions);
            screen.ApplyRequested += (_, _) => MessageBox.Show("適用しました。", "適用");
            screen.FinishRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }

        private void ShowPositionAccuracyMeasurementConditionScreen()
        {
            var screen = new PositionAccuracyMeasurementConditionScreen();
            screen.BackRequested += (_, _) => ShowSelectionScreen();
            screen.NextRequested += (_, conditions) => ShowPositionAccuracyMeasurementMeasuringScreen(conditions);
            ScreenHost.Content = screen;
        }

        private void ShowPositionAccuracyMeasurementMeasuringScreen(PositionAccuracyMeasurementConditions conditions)
        {
            var sessionFolder = SessionStorage.CreateSession("位置精度効果測定");
            SessionStorage.SaveConditions(sessionFolder, conditions);

            var screen = new PositionAccuracyMeasurementMeasuringScreen(conditions);
            screen.NextRequested += (_, measuredConditions) => ShowPositionAccuracyMeasurementResultScreen(measuredConditions);
            ScreenHost.Content = screen;
        }

        private void ShowPositionAccuracyMeasurementResultScreen(PositionAccuracyMeasurementConditions conditions)
        {
            var screen = new PositionAccuracyMeasurementResultScreen(conditions);
            screen.ApplyRequested += (_, _) => MessageBox.Show("適用しました。", "適用");
            screen.FinishRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }

        private void ShowTrajectoryAccuracyMeasurementConditionScreen()
        {
            var screen = new TrajectoryAccuracyMeasurementConditionScreen();
            screen.BackRequested += (_, _) => ShowSelectionScreen();
            screen.NextRequested += (_, conditions) => ShowTrajectoryAccuracyMeasurementMeasuringScreen(conditions);
            ScreenHost.Content = screen;
        }

        private void ShowTrajectoryAccuracyMeasurementMeasuringScreen(TrajectoryAccuracyMeasurementConditions conditions)
        {
            var sessionFolder = SessionStorage.CreateSession("軌跡精度効果測定");
            SessionStorage.SaveConditions(sessionFolder, conditions);

            var screen = new TrajectoryAccuracyMeasurementMeasuringScreen(conditions);
            screen.NextRequested += (_, measuredConditions) => ShowTrajectoryAccuracyMeasurementResultScreen(measuredConditions);
            ScreenHost.Content = screen;
        }

        private void ShowTrajectoryAccuracyMeasurementResultScreen(TrajectoryAccuracyMeasurementConditions conditions)
        {
            var screen = new TrajectoryAccuracyMeasurementResultScreen(conditions);
            screen.ApplyRequested += (_, _) => MessageBox.Show("適用しました。", "適用");
            screen.FinishRequested += (_, _) => ShowSelectionScreen();
            ScreenHost.Content = screen;
        }
    }
}
