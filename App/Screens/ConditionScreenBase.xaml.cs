using System.Windows;
using System.Windows.Controls;

namespace App.Screens;

public partial class ConditionScreenBase : UserControl
{
    public event EventHandler? BackToSelectionRequested;
    public event EventHandler? MeasureStartRequested;

    protected ConditionScreenBase(string processName)
    {
        InitializeComponent();
        ProcessNameText.Text = processName;
    }

    protected void SetBody(UIElement content)
    {
        BodyHost.Content = content;
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        BackToSelectionRequested?.Invoke(this, EventArgs.Empty);
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        MeasureStartRequested?.Invoke(this, EventArgs.Empty);
    }
}
