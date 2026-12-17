using System.Windows;
using App.Core;
using App.Screens;

namespace App;

public partial class MainWindow : Window
{
    private ProcessType _currentProcess;

    public MainWindow()
    {
        InitializeComponent();
        ShowProcessSelection();
    }

    private void ShowProcessSelection()
    {
        var screen = new ProcessSelectionScreen();
        screen.ProcessSelected += (_, type) =>
        {
            _currentProcess = type;
            ShowConditionScreen();
        };
        ScreenHost.Content = screen;
    }

    private void ShowConditionScreen()
    {
        var screen = ProcessScreenFactory.CreateConditionScreen(_currentProcess);
        screen.BackToSelectionRequested += (_, _) => ShowProcessSelection();
        screen.MeasureStartRequested += (_, _) => ShowMeasurementScreen();
        ScreenHost.Content = screen;
    }

    private void ShowMeasurementScreen()
    {
        var screen = ProcessScreenFactory.CreateMeasurementScreen(_currentProcess);
        screen.Completed += (_, outcome) => ShowResultScreen(outcome);
        ScreenHost.Content = screen;
    }

    private void ShowResultScreen(MeasurementOutcome outcome)
    {
        var screen = ProcessScreenFactory.CreateResultScreen(_currentProcess, outcome);
        screen.RetryRequested += (_, _) => ShowConditionScreen();
        screen.BackToSelectionRequested += (_, _) => ShowProcessSelection();
        ScreenHost.Content = screen;
    }
}
