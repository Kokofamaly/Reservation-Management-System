using Models.Enums;

namespace Models;

public class BookingServiceResponse
{
    public Booking? Booking { get; set; }
    public BookingServiceResponseEnum Response { get; set; }
}