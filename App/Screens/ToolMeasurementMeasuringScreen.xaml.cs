using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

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
            ReferencePositionStatusText.Text = "測定中";
            await Task.Delay(1000);
            ReferencePositionStatusText.Text = "完了";
            J5StartButton.IsEnabled = true;
        }

        private async void J5StartButton_Click(object sender, RoutedEventArgs e)
        {
            J5StartButton.IsEnabled = false;
            J5StatusText.Text = "測定中";
            await Task.Delay(1000);
            J5StatusText.Text = "完了";
            J6StartButton.IsEnabled = true;
        }

        private async void J6StartButton_Click(object sender, RoutedEventArgs e)
        {
            J6StartButton.IsEnabled = false;
            J6StatusText.Text = "測定中";
            await Task.Delay(1000);
            J6StatusText.Text = "完了";
            NextButton.IsEnabled = true;
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            NextRequested?.Invoke(this, _conditions);
        }
    }
}
