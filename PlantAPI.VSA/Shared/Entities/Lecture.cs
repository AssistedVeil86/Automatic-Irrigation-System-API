namespace PlantAPI.VSA.Shared.Entities;

public class Lecture : BaseEntity
{
    public int Moisture { get; set; }
    public Double Temperature { get; set; }
    public DateTime WateredDate { get; set; }
    public int WateredCount { get; set; }
    public int PlantId { get; set; }
    public Plant? Plant { get; set; }
}