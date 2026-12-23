using System.Windows;
using System.Windows.Controls;

namespace App.Screens
{
    public partial class ProcessSelectionScreen : UserControl
    {
        public event EventHandler<string>? ProcessSelected;

        public ProcessSelectionScreen()
        {
            InitializeComponent();
        }

        private void ProcessListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ProceedButton.IsEnabled = ProcessListBox.SelectedItem != null;
        }

        private void ProceedButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProcessListBox.SelectedItem is ListBoxItem { Content: string name })
            {
                ProcessSelected?.Invoke(this, name);
            }
        }
    }
}
