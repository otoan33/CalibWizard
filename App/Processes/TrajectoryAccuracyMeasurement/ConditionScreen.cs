using System.Windows;
using System.Windows.Controls;
using App.Screens;

namespace App.Processes.TrajectoryAccuracyMeasurement;

public sealed class ConditionScreen : ConditionScreenBase
{
    public ConditionScreen() : base("軌跡精度効果測定")
    {
        SetBody(new TextBlock
        {
            Text = "軌跡精度効果測定の条件入力欄（詳細はプロセスごとの個別仕様で定義）",
            TextWrapping = TextWrapping.Wrap,
            Style = (Style)Application.Current.FindResource("BodyText")
        });
    }
}
