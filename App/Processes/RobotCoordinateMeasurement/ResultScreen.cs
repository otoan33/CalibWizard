using System.Windows;
using System.Windows.Controls;
using App.Screens;

namespace App.Processes.RobotCoordinateMeasurement;

public sealed class ResultScreen : ResultScreenBase
{
    public ResultScreen(MeasurementOutcome outcome) : base("ロボット座標測定", outcome)
    {
        SetBody(new TextBlock
        {
            Text = "ロボット座標測定の結果表示欄（詳細はプロセスごとの個別仕様で定義）",
            TextWrapping = TextWrapping.Wrap,
            Style = (Style)Application.Current.FindResource("BodyText")
        });
    }
}
