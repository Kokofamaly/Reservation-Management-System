using Data.Models.Enums;

namespace Data.Models;

public class RoomServiceResponse
{
    public Room? Room { get; set; }
    public RoomServiceResponseEnum Response { get; set; }
}