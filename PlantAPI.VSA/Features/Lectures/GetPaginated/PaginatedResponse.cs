using PlantAPI.VSA.Shared.DTOs;

namespace PlantAPI.VSA.Features.Lectures.GetPaginated;

public sealed record PaginatedResponse
{
    public PaginatedResponse()
    {
        Lectures = new  List<LectureResponse>();
    }
    
    public List<LectureResponse> Lectures { get; init; }
    public int LecturesCount { get; init; }
}