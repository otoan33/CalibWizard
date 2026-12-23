using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace App.Screens
{
    public partial class TrajectoryAccuracyMeasurementMeasuringScreen : UserControl
    {
        private readonly TrajectoryAccuracyMeasurementConditions _conditions;

        public event EventHandler<TrajectoryAccuracyMeasurementConditions>? NextRequested;

        public TrajectoryAccuracyMeasurementMeasuringScreen(TrajectoryAccuracyMeasurementConditions conditions)
        {
            InitializeComponent();
            _conditions = conditions;

            ConditionText.Text =
                $"ツール番号={conditions.ToolNumber}  " +
                $"ハンド質量={conditions.HandMass}  " +
                $"重心位置=({conditions.CenterOfGravityX}, {conditions.CenterOfGravityY}, {conditions.CenterOfGravityZ})  " +
                $"測定ポイントファイル={conditions.MeasurementPointFilePath}";
        }

        private async void CompensationOffStartButton_Click(object sender, RoutedEventArgs e)
        {
            CompensationOffStartButton.IsEnabled = false;
            SetStatus(CompensationOffStatusText, "測定中", "Accent");
            await Task.Delay(1000);
            SetStatus(CompensationOffStatusText, "完了", "Success");
            CompensationOnStartButton.IsEnabled = true;
        }

        private async void CompensationOnStartButton_Click(object sender, RoutedEventArgs e)
        {
            CompensationOnStartButton.IsEnabled = false;
            SetStatus(CompensationOnStatusText, "測定中", "Accent");
            await Task.Delay(1000);
            SetStatus(CompensationOnStatusText, "完了", "Success");
            NextButton.IsEnabled = true;
        }

        private void SetStatus(TextBlock text, string label, string colorKey)
        {
            text.Text = label;
            text.Foreground = (Brush)FindResource(colorKey);
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            NextRequested?.Invoke(this, _conditions);
        }
    }
}
