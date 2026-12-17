using System.Windows;
using System.Windows.Controls;
using App.Screens;

namespace App.Processes.RobotCoordinateMeasurement;

public sealed class ConditionScreen : ConditionScreenBase
{
    public ConditionScreen() : base("ロボット座標測定")
    {
        SetBody(new TextBlock
        {
            Text = "ロボット座標測定の条件入力欄（詳細はプロセスごとの個別仕様で定義）",
            TextWrapping = TextWrapping.Wrap,
            Style = (Style)Application.Current.FindResource("BodyText")
        });
    }
}
