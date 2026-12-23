using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class ReducerRippleMeasurementResultScreen : UserControl
    {
        public event EventHandler? ApplyRequested;
        public event EventHandler? FinishRequested;

        public ReducerRippleMeasurementResultScreen(ReducerRippleMeasurementConditions conditions)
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
