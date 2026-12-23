using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly Regex NumericPattern = new(@"^-?\d*\.?\d*$");

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ProcessListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ProceedButton.IsEnabled = ProcessListBox.SelectedItem != null;
        }

        private void ProceedButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = ((ListBoxItem)ProcessListBox.SelectedItem).Content as string;

            if (selected == "ツール測定")
            {
                SelectionPanel.Visibility = Visibility.Collapsed;
                ToolMeasurementConditionPanel.Visibility = Visibility.Visible;
                return;
            }

            MessageBox.Show($"「{selected}」を選択しました。", "進む");
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ToolMeasurementConditionPanel.Visibility = Visibility.Collapsed;
            SelectionPanel.Visibility = Visibility.Visible;
        }

        private void NumericTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = (TextBox)sender;
            var proposedText = textBox.Text
                .Remove(textBox.SelectionStart, textBox.SelectionLength)
                .Insert(textBox.SelectionStart, e.Text);
            e.Handled = !NumericPattern.IsMatch(proposedText);
        }
    }
}
