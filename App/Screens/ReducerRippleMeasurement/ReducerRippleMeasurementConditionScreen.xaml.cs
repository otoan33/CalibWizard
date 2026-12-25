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
            ApplyDefaults();
        }

        private void ApplyDefaults()
        {
            var defaults = DefaultConditions.Load("ReducerRippleMeasurement");
            var targetAxis = defaults.GetText("TargetAxis");
            foreach (var radioButton in new[]
                     {
                         AxisJ1RadioButton, AxisJ2RadioButton, AxisJ3RadioButton,
                         AxisJ4RadioButton, AxisJ5RadioButton, AxisJ6RadioButton,
                     })
            {
                radioButton.IsChecked = (string)radioButton.Tag == targetAxis;
            }

            J1TextBox.Text = defaults.GetText("J1");
            J2TextBox.Text = defaults.GetText("J2");
            J3TextBox.Text = defaults.GetText("J3");
            J4TextBox.Text = defaults.GetText("J4");
            J5TextBox.Text = defaults.GetText("J5");
            J6TextBox.Text = defaults.GetText("J6");
            AngleMovementTextBox.Text = defaults.GetText("AngleMovement");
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

            if (!double.TryParse(J1TextBox.Text, out var j1) ||
                !double.TryParse(J2TextBox.Text, out var j2) ||
                !double.TryParse(J3TextBox.Text, out var j3) ||
                !double.TryParse(J4TextBox.Text, out var j4) ||
                !double.TryParse(J5TextBox.Text, out var j5) ||
                !double.TryParse(J6TextBox.Text, out var j6) ||
                !double.TryParse(AngleMovementTextBox.Text, out var angleMovement))
            {
                ValidationMessageText.Text = "NG：数値項目が数値として認識できません。";
                return;
            }

            ValidationMessageText.Text = "";

            var conditions = new ReducerRippleMeasurementConditions
            {
                TargetAxis = (string)selectedAxis.Tag,
                J1 = j1,
                J2 = j2,
                J3 = j3,
                J4 = j4,
                J5 = j5,
                J6 = j6,
                AngleMovement = angleMovement,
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
