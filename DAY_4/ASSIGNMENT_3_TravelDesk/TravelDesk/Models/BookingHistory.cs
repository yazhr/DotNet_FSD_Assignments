namespace TravelDesk.Models;

public class BookingHistory
{
    public string EmployeeId { get; set; } = "";
    public string HotelCode { get; set; } = "";
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int Nights { get; set; }
    public string RoomType { get; set; } = "";
    public decimal Amount { get; set; }
    public string ReservationReference { get; set; } = "";
}