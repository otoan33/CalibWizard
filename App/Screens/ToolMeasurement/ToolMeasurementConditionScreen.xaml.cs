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
            ApplyDefaults();
        }

        private void ApplyDefaults()
        {
            var defaults = DefaultConditions.Load("ToolMeasurement");
            J1TextBox.Text = defaults.GetText("J1");
            J2TextBox.Text = defaults.GetText("J2");
            J3TextBox.Text = defaults.GetText("J3");
            J4TextBox.Text = defaults.GetText("J4");
            J5TextBox.Text = defaults.GetText("J5");
            J6TextBox.Text = defaults.GetText("J6");
            J5StartTextBox.Text = defaults.GetText("J5Start");
            J5EndTextBox.Text = defaults.GetText("J5End");
            J5StepTextBox.Text = defaults.GetText("J5Step");
            J6StartTextBox.Text = defaults.GetText("J6Start");
            J6EndTextBox.Text = defaults.GetText("J6End");
            J6StepTextBox.Text = defaults.GetText("J6Step");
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
                J5StartTextBox, J5EndTextBox, J5StepTextBox, J6StartTextBox, J6EndTextBox, J6StepTextBox,
            };

            if (textBoxes.Any(tb => string.IsNullOrWhiteSpace(tb.Text)))
            {
                ValidationMessageText.Text = "NG：すべての項目を入力してください。";
                return;
            }

            var errors = new List<string>();

            var j1 = 0.0;
            var j2 = 0.0;
            var j3 = 0.0;
            var j4 = 0.0;
            var j5 = 0.0;
            var j6 = 0.0;

            if (!double.TryParse(J1TextBox.Text, out j1) ||
                !double.TryParse(J2TextBox.Text, out j2) ||
                !double.TryParse(J3TextBox.Text, out j3) ||
                !double.TryParse(J4TextBox.Text, out j4) ||
                !double.TryParse(J5TextBox.Text, out j5) ||
                !double.TryParse(J6TextBox.Text, out j6))
            {
                errors.Add("NG：基準位置の値が数値として認識できません。");
            }

            var j5Start = 0.0;
            var j5End = 0.0;
            var j5Step = 0.0;
            var j6Start = 0.0;
            var j6End = 0.0;
            var j6Step = 0.0;

            if (double.TryParse(J5StartTextBox.Text, out j5Start) &
                double.TryParse(J5EndTextBox.Text, out j5End) &
                double.TryParse(J5StepTextBox.Text, out j5Step))
            {
                if (j5Start >= j5End)
                {
                    errors.Add("NG：J5単軸測定は開始角度が終了角度より小さい値である必要があります。");
                }

                if (j5Step <= 0)
                {
                    errors.Add("NG：J5単軸測定のステップ幅は0より大きい値である必要があります。");
                }
            }
            else
            {
                errors.Add("NG：J5単軸測定の角度が数値として認識できません。");
            }

            if (double.TryParse(J6StartTextBox.Text, out j6Start) &
                double.TryParse(J6EndTextBox.Text, out j6End) &
                double.TryParse(J6StepTextBox.Text, out j6Step))
            {
                if (j6Start >= j6End)
                {
                    errors.Add("NG：J6単軸測定は開始角度が終了角度より小さい値である必要があります。");
                }

                if (j6Step <= 0)
                {
                    errors.Add("NG：J6単軸測定のステップ幅は0より大きい値である必要があります。");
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
                J1 = j1,
                J2 = j2,
                J3 = j3,
                J4 = j4,
                J5 = j5,
                J6 = j6,
                J5Start = j5Start,
                J5End = j5End,
                J5Step = j5Step,
                J6Start = j6Start,
                J6End = j6End,
                J6Step = j6Step,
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
