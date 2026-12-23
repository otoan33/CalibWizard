using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class PositionAccuracyMeasurementMeasuringScreen : UserControl
    {
        public event EventHandler? NextRequested;

        public PositionAccuracyMeasurementMeasuringScreen()
        {
            InitializeComponent();
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            NextRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
