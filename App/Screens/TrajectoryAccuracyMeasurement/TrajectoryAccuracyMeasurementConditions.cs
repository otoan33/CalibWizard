namespace App.Screens
{
    public sealed class TrajectoryAccuracyMeasurementConditions
    {
        public string ToolNumber { get; init; } = "";
        public string HandMass { get; init; } = "";
        public string CenterOfGravityX { get; init; } = "";
        public string CenterOfGravityY { get; init; } = "";
        public string CenterOfGravityZ { get; init; } = "";
        public string MeasurementPointFilePath { get; init; } = "";
    }
}
