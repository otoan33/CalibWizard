using System.Windows;
using System.Windows.Controls;
using App.Screens;

namespace App.Processes.TrajectoryAccuracyMeasurement;

public sealed class ResultScreen : ResultScreenBase
{
    public ResultScreen(MeasurementOutcome outcome) : base("軌跡精度効果測定", outcome)
    {
        SetBody(new TextBlock
        {
            Text = "軌跡精度効果測定の結果表示欄（詳細はプロセスごとの個別仕様で定義）",
            TextWrapping = TextWrapping.Wrap,
            Style = (Style)Application.Current.FindResource("BodyText")
        });
    }
}
