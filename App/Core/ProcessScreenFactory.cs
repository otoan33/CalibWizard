using App.Screens;

namespace App.Core;

public static class ProcessScreenFactory
{
    public static ConditionScreenBase CreateConditionScreen(ProcessType type) => type switch
    {
        ProcessType.ToolMeasurement => new Processes.ToolMeasurement.ConditionScreen(),
        ProcessType.RobotCoordinateMeasurement => new Processes.RobotCoordinateMeasurement.ConditionScreen(),
        ProcessType.ReducerRippleMeasurement => new Processes.ReducerRippleMeasurement.ConditionScreen(),
        ProcessType.KinematicErrorMeasurement => new Processes.KinematicErrorMeasurement.ConditionScreen(),
        ProcessType.PositionAccuracyMeasurement => new Processes.PositionAccuracyMeasurement.ConditionScreen(),
        ProcessType.TrajectoryAccuracyMeasurement => new Processes.TrajectoryAccuracyMeasurement.ConditionScreen(),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    public static MeasurementScreenBase CreateMeasurementScreen(ProcessType type) => type switch
    {
        ProcessType.ToolMeasurement => new Processes.ToolMeasurement.MeasurementScreen(),
        ProcessType.RobotCoordinateMeasurement => new Processes.RobotCoordinateMeasurement.MeasurementScreen(),
        ProcessType.ReducerRippleMeasurement => new Processes.ReducerRippleMeasurement.MeasurementScreen(),
        ProcessType.KinematicErrorMeasurement => new Processes.KinematicErrorMeasurement.MeasurementScreen(),
        ProcessType.PositionAccuracyMeasurement => new Processes.PositionAccuracyMeasurement.MeasurementScreen(),
        ProcessType.TrajectoryAccuracyMeasurement => new Processes.TrajectoryAccuracyMeasurement.MeasurementScreen(),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    public static ResultScreenBase CreateResultScreen(ProcessType type, MeasurementOutcome outcome) => type switch
    {
        ProcessType.ToolMeasurement => new Processes.ToolMeasurement.ResultScreen(outcome),
        ProcessType.RobotCoordinateMeasurement => new Processes.RobotCoordinateMeasurement.ResultScreen(outcome),
        ProcessType.ReducerRippleMeasurement => new Processes.ReducerRippleMeasurement.ResultScreen(outcome),
        ProcessType.KinematicErrorMeasurement => new Processes.KinematicErrorMeasurement.ResultScreen(outcome),
        ProcessType.PositionAccuracyMeasurement => new Processes.PositionAccuracyMeasurement.ResultScreen(outcome),
        ProcessType.TrajectoryAccuracyMeasurement => new Processes.TrajectoryAccuracyMeasurement.ResultScreen(outcome),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
