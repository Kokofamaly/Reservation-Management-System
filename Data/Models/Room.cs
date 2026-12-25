namespace Data.Models;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Location { get; set; } = string.Empty;
    public List<Booking> Bookings { get; set; } = new();
    public bool IsActive { get; set; }
}

