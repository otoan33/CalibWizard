using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace App.Screens
{
    public partial class RobotCoordinateMeasurementMeasuringScreen : UserControl
    {
        private readonly RobotCoordinateMeasurementConditions _conditions;

        public event EventHandler<RobotCoordinateMeasurementConditions>? NextRequested;

        public RobotCoordinateMeasurementMeasuringScreen(RobotCoordinateMeasurementConditions conditions)
        {
            InitializeComponent();
            _conditions = conditions;

            OffsetText.Text = $"X offset={conditions.XOffset}  Y offset={conditions.YOffset}  Z offset={conditions.ZOffset}";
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
