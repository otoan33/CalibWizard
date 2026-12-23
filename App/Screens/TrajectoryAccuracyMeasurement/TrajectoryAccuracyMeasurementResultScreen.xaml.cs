using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class TrajectoryAccuracyMeasurementResultScreen : UserControl
    {
        public event EventHandler? ApplyRequested;
        public event EventHandler? FinishRequested;

        public TrajectoryAccuracyMeasurementResultScreen(TrajectoryAccuracyMeasurementConditions conditions)
        {
            InitializeComponent();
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
