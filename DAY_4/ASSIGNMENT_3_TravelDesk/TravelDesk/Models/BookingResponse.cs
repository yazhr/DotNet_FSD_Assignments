namespace TravelDesk.Models;

public class BookingResponse
{
    public bool IsSuccess { get; set; }
    public string ReservationReference { get; set; } = "";
    public decimal AmountInINR { get; set; }
    public string Message { get; set; } = "";
}