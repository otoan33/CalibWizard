using System.Windows;
using System.Windows.Controls;
using App.Screens;

namespace App.Processes.ReducerRippleMeasurement;

public sealed class ResultScreen : ResultScreenBase
{
    public ResultScreen(MeasurementOutcome outcome) : base("減速機うねり測定", outcome)
    {
        SetBody(new TextBlock
        {
            Text = "減速機うねり測定の結果表示欄（詳細はプロセスごとの個別仕様で定義）",
            TextWrapping = TextWrapping.Wrap,
            Style = (Style)Application.Current.FindResource("BodyText")
        });
    }
}
