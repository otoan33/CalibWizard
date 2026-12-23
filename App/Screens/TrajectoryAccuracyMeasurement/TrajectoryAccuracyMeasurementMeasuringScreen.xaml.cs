using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class TrajectoryAccuracyMeasurementMeasuringScreen : UserControl
    {
        public event EventHandler? NextRequested;

        public TrajectoryAccuracyMeasurementMeasuringScreen()
        {
            InitializeComponent();
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            NextRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
