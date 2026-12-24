using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class ToolMeasurementResultScreen : UserControl
    {
        public event EventHandler? ApplyRequested;
        public event EventHandler? FinishRequested;

        public ToolMeasurementResultScreen(ToolMeasurementConditions conditions)
        {
            InitializeComponent();

            ReferencePositionText.Text =
                $"J1={conditions.J1}  J2={conditions.J2}  J3={conditions.J3}  " +
                $"J4={conditions.J4}  J5={conditions.J5}  J6={conditions.J6}";
            J5RangeText.Text = $"開始角度={conditions.J5Start}  終了角度={conditions.J5End}  ステップ幅={conditions.J5Step}";
            J6RangeText.Text = $"開始角度={conditions.J6Start}  終了角度={conditions.J6End}  ステップ幅={conditions.J6Step}";
        }

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyRequested?.Invoke(this, EventArgs.Empty);
        }

        private void FinishButton_Click(object sender, RoutedEventArgs e)
        {
            FinishRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
