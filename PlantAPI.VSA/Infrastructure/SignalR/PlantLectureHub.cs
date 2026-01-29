using Microsoft.AspNetCore.SignalR;

namespace PlantAPI.VSA.Infrastructure.SignalR;

public class PlantLectureHub : Hub
{
    public async Task ReceiveSensorLecture(int moisture, int wateredCount, double Temp, DateTime date)
    {
        await Clients.All.SendAsync("ReceiveSensorLecture", moisture, wateredCount, Temp, date);
    }
}