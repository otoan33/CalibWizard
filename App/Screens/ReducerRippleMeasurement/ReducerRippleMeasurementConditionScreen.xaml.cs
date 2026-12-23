using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace App.Screens
{
    public partial class ReducerRippleMeasurementConditionScreen : UserControl
    {
        private static readonly Regex NumericPattern = new(@"^-?\d*\.?\d*$");

        public event EventHandler? BackRequested;
        public event EventHandler<ReducerRippleMeasurementConditions>? NextRequested;

        public ReducerRippleMeasurementConditionScreen()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            var axisButtons = new[]
            {
                AxisJ1RadioButton, AxisJ2RadioButton, AxisJ3RadioButton,
                AxisJ4RadioButton, AxisJ5RadioButton, AxisJ6RadioButton,
            };
            var selectedAxis = axisButtons.FirstOrDefault(rb => rb.IsChecked == true);

            if (selectedAxis is null)
            {
                ValidationMessageText.Text = "NG：対象軸を選択してください。";
                return;
            }

            var textBoxes = new[] { J1TextBox, J2TextBox, J3TextBox, J4TextBox, J5TextBox, J6TextBox, AngleMovementTextBox };

            if (textBoxes.Any(tb => string.IsNullOrWhiteSpace(tb.Text)))
            {
                ValidationMessageText.Text = "NG：すべての項目を入力してください。";
                return;
            }

            ValidationMessageText.Text = "";

            var conditions = new ReducerRippleMeasurementConditions
            {
                TargetAxis = (string)selectedAxis.Tag,
                J1 = J1TextBox.Text,
                J2 = J2TextBox.Text,
                J3 = J3TextBox.Text,
                J4 = J4TextBox.Text,
                J5 = J5TextBox.Text,
                J6 = J6TextBox.Text,
                AngleMovement = AngleMovementTextBox.Text,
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
