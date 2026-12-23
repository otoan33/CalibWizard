using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace App.Screens
{
    public partial class GeometryErrorMeasurementMeasuringScreen : UserControl
    {
        private readonly GeometryErrorMeasurementConditions _conditions;

        public event EventHandler<GeometryErrorMeasurementConditions>? NextRequested;

        public GeometryErrorMeasurementMeasuringScreen(GeometryErrorMeasurementConditions conditions)
        {
            InitializeComponent();
            _conditions = conditions;

            ConditionText.Text =
                $"ツール番号={conditions.ToolNumber}  " +
                $"ハンド質量={conditions.HandMass}  " +
                $"重心位置=({conditions.CenterOfGravityX}, {conditions.CenterOfGravityY}, {conditions.CenterOfGravityZ})  " +
                $"測定ポイントファイル={conditions.MeasurementPointFilePath}";
        }

        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartButton.IsEnabled = false;
            SetStatus("測定中", "Accent");
            await Task.Delay(1000);
            SetStatus("完了", "Success");
            NextButton.IsEnabled = true;
        }

        private void SetStatus(string label, string colorKey)
        {
            StatusText.Text = label;
            StatusText.Foreground = (Brush)FindResource(colorKey);
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            NextRequested?.Invoke(this, _conditions);
        }
    }
}
