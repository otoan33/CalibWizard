namespace App.Screens
{
    public sealed class TrajectoryAccuracyMeasurementConditions
    {
        public int ToolNumber { get; init; }
        public double HandMass { get; init; }
        public double CenterOfGravityX { get; init; }
        public double CenterOfGravityY { get; init; }
        public double CenterOfGravityZ { get; init; }
        public string MeasurementPointFilePath { get; init; } = "";
    }
}
