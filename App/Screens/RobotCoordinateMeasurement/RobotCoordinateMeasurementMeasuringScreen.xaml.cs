using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class RobotCoordinateMeasurementMeasuringScreen : UserControl
    {
        public event EventHandler? NextRequested;

        public RobotCoordinateMeasurementMeasuringScreen()
        {
            InitializeComponent();
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            NextRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
