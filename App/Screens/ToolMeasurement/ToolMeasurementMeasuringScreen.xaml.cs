using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace App.Screens
{
    public partial class ToolMeasurementMeasuringScreen : UserControl
    {
        private readonly ToolMeasurementConditions _conditions;

        public event EventHandler<ToolMeasurementConditions>? NextRequested;

        public ToolMeasurementMeasuringScreen(ToolMeasurementConditions conditions)
        {
            InitializeComponent();
            _conditions = conditions;

            ReferencePositionText.Text =
                $"J1={conditions.J1}  J2={conditions.J2}  J3={conditions.J3}  " +
                $"J4={conditions.J4}  J5={conditions.J5}  J6={conditions.J6}";
            J5RangeText.Text = $"開始角度={conditions.J5Start}  終了角度={conditions.J5End}";
            J6RangeText.Text = $"開始角度={conditions.J6Start}  終了角度={conditions.J6End}";
        }

        private async void ReferencePositionStartButton_Click(object sender, RoutedEventArgs e)
        {
            ReferencePositionStartButton.IsEnabled = false;
            SetStatus(ReferencePositionStatusText, "測定中", "Accent");
            await Task.Delay(1000);
            SetStatus(ReferencePositionStatusText, "完了", "Success");
            J5StartButton.IsEnabled = true;
        }

        private async void J5StartButton_Click(object sender, RoutedEventArgs e)
        {
            J5StartButton.IsEnabled = false;
            SetStatus(J5StatusText, "測定中", "Accent");
            await Task.Delay(1000);
            SetStatus(J5StatusText, "完了", "Success");
            J6StartButton.IsEnabled = true;
        }

        private async void J6StartButton_Click(object sender, RoutedEventArgs e)
        {
            J6StartButton.IsEnabled = false;
            SetStatus(J6StatusText, "測定中", "Accent");
            await Task.Delay(1000);
            SetStatus(J6StatusText, "完了", "Success");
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
