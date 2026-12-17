using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace App.Screens;

public partial class MeasurementScreenBase : UserControl
{
    private readonly DispatcherTimer _simulationTimer;

    public event EventHandler<MeasurementOutcome>? Completed;

    protected MeasurementScreenBase(string processName)
    {
        InitializeComponent();
        ProcessNameText.Text = processName;

        // 画面のみのプロトタイプのため、実測の代わりに一定時間後の完了をシミュレートする。
        _simulationTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _simulationTimer.Tick += (_, _) => Finish(MeasurementOutcome.Success);
        _simulationTimer.Start();
    }

    protected void SetMessage(string text)
    {
        MessageText.Text = text;
    }

    private void Finish(MeasurementOutcome outcome)
    {
        _simulationTimer.Stop();
        Completed?.Invoke(this, outcome);
    }

    private void InterruptButton_Click(object sender, RoutedEventArgs e)
    {
        Finish(MeasurementOutcome.Interrupted);
    }
}
