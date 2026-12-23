using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class TrajectoryAccuracyMeasurementConditionScreen : UserControl
    {
        public event EventHandler? BackRequested;
        public event EventHandler? NextRequested;

        public TrajectoryAccuracyMeasurementConditionScreen()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            NextRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
