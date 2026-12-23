using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;

namespace App.Screens
{
    public partial class TrajectoryAccuracyMeasurementConditionScreen : UserControl
    {
        private static readonly Regex NumericPattern = new(@"^-?\d*\.?\d*$");

        public event EventHandler? BackRequested;
        public event EventHandler<TrajectoryAccuracyMeasurementConditions>? NextRequested;

        public TrajectoryAccuracyMeasurementConditionScreen()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void SelectFileButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "測定ポイントファイル (*.csv;*.txt)|*.csv;*.txt|すべてのファイル (*.*)|*.*",
            };

            if (dialog.ShowDialog() == true)
            {
                MeasurementPointFileTextBox.Text = dialog.FileName;
            }
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            var textBoxes = new[]
            {
                ToolNumberTextBox, HandMassTextBox, CenterOfGravityXTextBox,
                CenterOfGravityYTextBox, CenterOfGravityZTextBox,
            };

            if (textBoxes.Any(tb => string.IsNullOrWhiteSpace(tb.Text)))
            {
                ValidationMessageText.Text = "NG：すべての項目を入力してください。";
                return;
            }

            if (string.IsNullOrWhiteSpace(MeasurementPointFileTextBox.Text))
            {
                ValidationMessageText.Text = "NG：測定ポイントファイルを選択してください。";
                return;
            }

            ValidationMessageText.Text = "";

            var conditions = new TrajectoryAccuracyMeasurementConditions
            {
                ToolNumber = ToolNumberTextBox.Text,
                HandMass = HandMassTextBox.Text,
                CenterOfGravityX = CenterOfGravityXTextBox.Text,
                CenterOfGravityY = CenterOfGravityYTextBox.Text,
                CenterOfGravityZ = CenterOfGravityZTextBox.Text,
                MeasurementPointFilePath = MeasurementPointFileTextBox.Text,
            };
            NextRequested?.Invoke(this, conditions);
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
