using System.Windows;
using System.Windows.Controls;
using App.Screens;

namespace App.Processes.PositionAccuracyMeasurement;

public sealed class ResultScreen : ResultScreenBase
{
    public ResultScreen(MeasurementOutcome outcome) : base("位置精度効果測定", outcome)
    {
        SetBody(new TextBlock
        {
            Text = "位置精度効果測定の結果表示欄（詳細はプロセスごとの個別仕様で定義）",
            TextWrapping = TextWrapping.Wrap,
            Style = (Style)Application.Current.FindResource("BodyText")
        });
    }
}
