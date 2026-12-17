namespace App.Core;

public static class ProcessCatalog
{
    public static readonly IReadOnlyList<(ProcessType Type, string DisplayName)> All = new (ProcessType, string)[]
    {
        (ProcessType.ToolMeasurement, "ツール測定"),
        (ProcessType.RobotCoordinateMeasurement, "ロボット座標測定"),
        (ProcessType.ReducerRippleMeasurement, "減速機うねり測定"),
        (ProcessType.KinematicErrorMeasurement, "機構誤差測定"),
        (ProcessType.PositionAccuracyMeasurement, "位置精度効果測定"),
        (ProcessType.TrajectoryAccuracyMeasurement, "軌跡精度効果測定"),
    };
}
