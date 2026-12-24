using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace App.Screens
{
    public partial class ToolMeasurementMeasuringScreen : UserControl
    {
        private readonly string _sessionFolder;
        private readonly ToolMeasurementConditions _conditions;

        public event EventHandler<ToolMeasurementConditions>? NextRequested;

        public ToolMeasurementMeasuringScreen(string sessionFolder, ToolMeasurementConditions conditions)
        {
            InitializeComponent();
            _sessionFolder = sessionFolder;
            _conditions = conditions;

            ReferencePositionText.Text =
                $"J1={conditions.J1}  J2={conditions.J2}  J3={conditions.J3}  " +
                $"J4={conditions.J4}  J5={conditions.J5}  J6={conditions.J6}";
            J5RangeText.Text = $"開始角度={conditions.J5Start}  終了角度={conditions.J5End}  ステップ幅={conditions.J5Step}";
            J6RangeText.Text = $"開始角度={conditions.J6Start}  終了角度={conditions.J6End}  ステップ幅={conditions.J6Step}";
        }

        private async void ReferencePositionStartButton_Click(object sender, RoutedEventArgs e)
        {
            ReferencePositionStartButton.IsEnabled = false;
            SetStatus(ReferencePositionStatusText, "測定中", "Accent",
                $"目標角度 J1={_conditions.J1} J2={_conditions.J2} J3={_conditions.J3} " +
                $"J4={_conditions.J4} J5={_conditions.J5} J6={_conditions.J6}");
            await Task.Delay(1000);

            var csv = SessionStorage.CreateCsv(_sessionFolder, "reference_position.csv", "J1,J2,J3,J4,J5,J6,MeasuredX,MeasuredY,MeasuredZ");
            double x = 0;
            double y = 0;
            double z = 0;
            SessionStorage.WriteCsvLine(csv,
                $"{_conditions.J1},{_conditions.J2},{_conditions.J3},{_conditions.J4},{_conditions.J5},{_conditions.J6},{x},{y},{z}");
            SessionStorage.CloseCsv(csv);

            SetStatus(ReferencePositionStatusText, "完了", "Success");
            J5StartButton.IsEnabled = true;
        }

        private async void J5StartButton_Click(object sender, RoutedEventArgs e)
        {
            J5StartButton.IsEnabled = false;

            var csv = SessionStorage.CreateCsv(_sessionFolder, "j5_scan.csv", "J1,J2,J3,J4,J5,J6,MeasuredX,MeasuredY,MeasuredZ");
            double x = 0;
            double y = 0;
            double z = 0;

            var pointCount = (int)Math.Floor((_conditions.J5End - _conditions.J5Start) / _conditions.J5Step + 1e-9) + 1;
            for (var i = 0; i < pointCount; i++)
            {
                var j5 = _conditions.J5Start + (i * _conditions.J5Step);
                SetStatus(J5StatusText, "測定中", "Accent", $"目標角度 J5={j5}");
                await Task.Delay(100);

                SessionStorage.WriteCsvLine(csv,
                    $"{_conditions.J1},{_conditions.J2},{_conditions.J3},{_conditions.J4},{j5},{_conditions.J6},{x},{y},{z}");
            }

            SessionStorage.CloseCsv(csv);

            SetStatus(J5StatusText, "完了", "Success");
            J6StartButton.IsEnabled = true;
        }

        private async void J6StartButton_Click(object sender, RoutedEventArgs e)
        {
            J6StartButton.IsEnabled = false;

            var csv = SessionStorage.CreateCsv(_sessionFolder, "j6_scan.csv", "J1,J2,J3,J4,J5,J6,MeasuredX,MeasuredY,MeasuredZ");
            double x = 0;
            double y = 0;
            double z = 0;

            var pointCount = (int)Math.Floor((_conditions.J6End - _conditions.J6Start) / _conditions.J6Step + 1e-9) + 1;
            for (var i = 0; i < pointCount; i++)
            {
                var j6 = _conditions.J6Start + (i * _conditions.J6Step);
                SetStatus(J6StatusText, "測定中", "Accent", $"目標角度 J6={j6}");
                await Task.Delay(100);

                SessionStorage.WriteCsvLine(csv,
                    $"{_conditions.J1},{_conditions.J2},{_conditions.J3},{_conditions.J4},{_conditions.J5},{j6},{x},{y},{z}");
            }

            SessionStorage.CloseCsv(csv);

            SetStatus(J6StatusText, "完了", "Success");
            NextButton.IsEnabled = true;
        }

        private void SetStatus(TextBlock text, string label, string colorKey, string? detail = null)
        {
            text.Text = detail is null ? label : $"{label}（{detail}）";
            text.Foreground = (Brush)FindResource(colorKey);
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            NextRequested?.Invoke(this, _conditions);
        }
    }
}
