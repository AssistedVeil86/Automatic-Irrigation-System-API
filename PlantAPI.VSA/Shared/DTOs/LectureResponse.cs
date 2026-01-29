namespace PlantAPI.VSA.Shared.DTOs;

public sealed record LectureResponse
{
    public int Moisture { get; init; }
    public Double Temperature { get; init; }
    public DateTime WateredDate { get; init; }
    public int WateredCount { get; init; }
    public int PlantId { get; init; }
}