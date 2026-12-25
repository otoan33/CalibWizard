using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace App.Screens
{
    public partial class RobotCoordinateMeasurementConditionScreen : UserControl
    {
        private static readonly Regex NumericPattern = new(@"^-?\d*\.?\d*$");

        public event EventHandler? BackRequested;
        public event EventHandler<RobotCoordinateMeasurementConditions>? NextRequested;

        public RobotCoordinateMeasurementConditionScreen()
        {
            InitializeComponent();
            ApplyDefaults();
        }

        private void ApplyDefaults()
        {
            var defaults = DefaultConditions.Load("RobotCoordinateMeasurement");
            XOffsetTextBox.Text = defaults.GetText("XOffset");
            YOffsetTextBox.Text = defaults.GetText("YOffset");
            ZOffsetTextBox.Text = defaults.GetText("ZOffset");
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            var textBoxes = new[] { XOffsetTextBox, YOffsetTextBox, ZOffsetTextBox };

            if (textBoxes.Any(tb => string.IsNullOrWhiteSpace(tb.Text)))
            {
                ValidationMessageText.Text = "NG：すべての項目を入力してください。";
                return;
            }

            if (!double.TryParse(XOffsetTextBox.Text, out var xOffset) ||
                !double.TryParse(YOffsetTextBox.Text, out var yOffset) ||
                !double.TryParse(ZOffsetTextBox.Text, out var zOffset))
            {
                ValidationMessageText.Text = "NG：オフセットの値が数値として認識できません。";
                return;
            }

            ValidationMessageText.Text = "";

            var conditions = new RobotCoordinateMeasurementConditions
            {
                XOffset = xOffset,
                YOffset = yOffset,
                ZOffset = zOffset,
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
