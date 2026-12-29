namespace TravelDesk.Models;

public class BookingRequest
{
    public string EmployeeId { get; set; } = "";
    public string HotelCode { get; set; } = "";
    public DateTime CheckInDate { get; set; }
    public int Nights { get; set; }
    public string RoomType { get; set; } = "";
    public decimal TotalAmount { get; set; }
}