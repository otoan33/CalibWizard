using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class ReducerRippleMeasurementMeasuringScreen : UserControl
    {
        public event EventHandler? NextRequested;

        public ReducerRippleMeasurementMeasuringScreen()
        {
            InitializeComponent();
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            NextRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
