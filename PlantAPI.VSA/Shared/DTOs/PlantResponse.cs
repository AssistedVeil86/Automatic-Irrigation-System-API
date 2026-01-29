using PlantAPI.VSA.Shared.Entities;
using PlantAPI.VSA.Shared.Enums;

namespace PlantAPI.VSA.Shared.DTOs;

public sealed record PlantResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = String.Empty;
    public string Description { get; init; } = String.Empty;
    public string Type { get; init; } = String.Empty;
    public SunDemand? SunDemand { get; init; }
    public IrrigationDemand? IrrigationDemand { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}