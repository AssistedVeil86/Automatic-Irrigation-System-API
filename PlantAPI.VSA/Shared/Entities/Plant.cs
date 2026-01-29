using PlantAPI.VSA.Shared.Enums;

namespace PlantAPI.VSA.Shared.Entities;

public class Plant : BaseEntity
{
    public Plant()
    {
        Lectures = new List<Lecture?>();
    }
    
    public string Name { get; set; } = String.Empty;
    public string? Type { get; set; } = String.Empty;
    public SunDemand? SunDemand { get; set; }
    public IrrigationDemand? IrrigationDemand { get; set; }
    public string Description { get; set; } = String.Empty;
    public int UserId { get; set; }
    public User? User { get; set; }
    public ICollection<Lecture?> Lectures { get; set; }
}