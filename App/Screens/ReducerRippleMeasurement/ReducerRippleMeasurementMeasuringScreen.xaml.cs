using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace App.Screens
{
    public partial class ReducerRippleMeasurementMeasuringScreen : UserControl
    {
        private readonly ReducerRippleMeasurementConditions _conditions;

        public event EventHandler<ReducerRippleMeasurementConditions>? NextRequested;

        public ReducerRippleMeasurementMeasuringScreen(ReducerRippleMeasurementConditions conditions)
        {
            InitializeComponent();
            _conditions = conditions;

            ConditionText.Text =
                $"対象軸={conditions.TargetAxis}  " +
                $"開始姿勢：J1={conditions.J1} J2={conditions.J2} J3={conditions.J3} " +
                $"J4={conditions.J4} J5={conditions.J5} J6={conditions.J6}  " +
                $"角度移動量={conditions.AngleMovement}";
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
