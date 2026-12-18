using Models.Enums;

namespace Models;

public class RoomServiceResponse
{
    public Room? Room { get; set; }
    public RoomServiceResponseEnum Response { get; set; }
}