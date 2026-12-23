using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace App.Screens
{
    public partial class ToolMeasurementConditionScreen : UserControl
    {
        private static readonly Regex NumericPattern = new(@"^-?\d*\.?\d*$");

        public event EventHandler? BackRequested;
        public event EventHandler<ToolMeasurementConditions>? NextRequested;

        public ToolMeasurementConditionScreen()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            var textBoxes = new[]
            {
                J1TextBox, J2TextBox, J3TextBox, J4TextBox, J5TextBox, J6TextBox,
                J5StartTextBox, J5EndTextBox, J6StartTextBox, J6EndTextBox,
            };

            if (textBoxes.Any(tb => string.IsNullOrWhiteSpace(tb.Text)))
            {
                ValidationMessageText.Text = "NG：すべての項目を入力してください。";
                return;
            }

            var errors = new List<string>();

            if (double.TryParse(J5StartTextBox.Text, out var j5Start) &&
                double.TryParse(J5EndTextBox.Text, out var j5End))
            {
                if (j5Start >= j5End)
                {
                    errors.Add("NG：J5単軸測定は開始角度が終了角度より小さい値である必要があります。");
                }
            }
            else
            {
                errors.Add("NG：J5単軸測定の角度が数値として認識できません。");
            }

            if (double.TryParse(J6StartTextBox.Text, out var j6Start) &&
                double.TryParse(J6EndTextBox.Text, out var j6End))
            {
                if (j6Start >= j6End)
                {
                    errors.Add("NG：J6単軸測定は開始角度が終了角度より小さい値である必要があります。");
                }
            }
            else
            {
                errors.Add("NG：J6単軸測定の角度が数値として認識できません。");
            }

            if (errors.Count > 0)
            {
                ValidationMessageText.Text = string.Join("\n", errors);
                return;
            }

            ValidationMessageText.Text = "";

            var conditions = new ToolMeasurementConditions
            {
                J1 = J1TextBox.Text,
                J2 = J2TextBox.Text,
                J3 = J3TextBox.Text,
                J4 = J4TextBox.Text,
                J5 = J5TextBox.Text,
                J6 = J6TextBox.Text,
                J5Start = J5StartTextBox.Text,
                J5End = J5EndTextBox.Text,
                J6Start = J6StartTextBox.Text,
                J6End = J6EndTextBox.Text,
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

        private void J1TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
