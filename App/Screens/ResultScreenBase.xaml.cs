using System.Windows;
using System.Windows.Controls;

namespace App.Screens;

public partial class ResultScreenBase : UserControl
{
    public event EventHandler? SaveRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? BackToSelectionRequested;

    protected ResultScreenBase(string processName, MeasurementOutcome outcome)
    {
        InitializeComponent();
        ProcessNameText.Text = processName;
        OutcomeText.Text = "測定結果: " + outcome switch
        {
            MeasurementOutcome.Success => "成功",
            MeasurementOutcome.Failure => "失敗",
            MeasurementOutcome.Interrupted => "中断",
            _ => "-"
        };
    }

    protected void SetBody(UIElement content)
    {
        BodyHost.Content = content;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        SaveRequested?.Invoke(this, EventArgs.Empty);
    }

    private void RetryButton_Click(object sender, RoutedEventArgs e)
    {
        RetryRequested?.Invoke(this, EventArgs.Empty);
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        BackToSelectionRequested?.Invoke(this, EventArgs.Empty);
    }
}
