using System.Windows;
using System.Windows.Controls;
using App.Screens;

namespace App.Processes.ReducerRippleMeasurement;

public sealed class ConditionScreen : ConditionScreenBase
{
    public ConditionScreen() : base("減速機うねり測定")
    {
        SetBody(new TextBlock
        {
            Text = "減速機うねり測定の条件入力欄（詳細はプロセスごとの個別仕様で定義）",
            TextWrapping = TextWrapping.Wrap,
            Style = (Style)Application.Current.FindResource("BodyText")
        });
    }
}
