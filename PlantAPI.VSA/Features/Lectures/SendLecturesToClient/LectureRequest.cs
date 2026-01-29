namespace PlantAPI.VSA.Features.Lectures.SendLecturesToClient;

public sealed record LectureRequest
{
    public int MoistureValue { get; init; }
    public int WateredCount { get; init; }
    public Double TemperatureValue { get; init; }
}