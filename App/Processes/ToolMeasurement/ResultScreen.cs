using System.Windows;
using System.Windows.Controls;
using App.Screens;

namespace App.Processes.ToolMeasurement;

public sealed class ResultScreen : ResultScreenBase
{
    public ResultScreen(MeasurementOutcome outcome) : base("ツール測定", outcome)
    {
        SetBody(new TextBlock
        {
            Text = "ツール測定の結果表示欄（詳細はプロセスごとの個別仕様で定義）",
            TextWrapping = TextWrapping.Wrap,
            Style = (Style)Application.Current.FindResource("BodyText")
        });
    }
}
