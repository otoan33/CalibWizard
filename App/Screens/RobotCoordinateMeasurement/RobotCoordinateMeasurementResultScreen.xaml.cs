using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class RobotCoordinateMeasurementResultScreen : UserControl
    {
        public event EventHandler? ApplyRequested;
        public event EventHandler? FinishRequested;

        public RobotCoordinateMeasurementResultScreen(RobotCoordinateMeasurementConditions conditions)
        {
            InitializeComponent();

            OffsetText.Text = $"X offset={conditions.XOffset}  Y offset={conditions.YOffset}  Z offset={conditions.ZOffset}";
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
