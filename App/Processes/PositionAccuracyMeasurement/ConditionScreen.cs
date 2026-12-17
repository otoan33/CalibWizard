using System.Windows;
using System.Windows.Controls;
using App.Screens;

namespace App.Processes.PositionAccuracyMeasurement;

public sealed class ConditionScreen : ConditionScreenBase
{
    public ConditionScreen() : base("位置精度効果測定")
    {
        SetBody(new TextBlock
        {
            Text = "位置精度効果測定の条件入力欄（詳細はプロセスごとの個別仕様で定義）",
            TextWrapping = TextWrapping.Wrap,
            Style = (Style)Application.Current.FindResource("BodyText")
        });
    }
}
