using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class RobotCoordinateMeasurementConditionScreen : UserControl
    {
        public event EventHandler? BackRequested;
        public event EventHandler? NextRequested;

        public RobotCoordinateMeasurementConditionScreen()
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
