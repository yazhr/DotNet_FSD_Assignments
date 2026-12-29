using TravelDesk.Interfaces;
using TravelDesk.Models;

namespace TravelDesk.Services;

public class BookingService
{
    private readonly List<BookingHistory> bookingHistory = new();

    public BookingResponse CreateBooking(
        IHotelBookingProvider provider,
        BookingRequest request)
    {
        string validationMessage = ValidateRequest(request);

        if (!string.IsNullOrEmpty(validationMessage))
        {
            return new BookingResponse
            {
                IsSuccess = false,
                Message = validationMessage
            };
        }

        BookingResponse response = provider.BookHotel(request);

        if (response.IsSuccess)
        {
            bookingHistory.Add(new BookingHistory
            {
                EmployeeId = request.EmployeeId,
                HotelCode = request.HotelCode,
                CheckInDate = request.CheckInDate,
                CheckOutDate = request.CheckInDate.AddDays(request.Nights),
                Nights = request.Nights,
                RoomType = request.RoomType,
                Amount = response.AmountInINR,
                ReservationReference = response.ReservationReference
            });
        }

        return response;
    }

    private string ValidateRequest(BookingRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.EmployeeId))
            return "Employee ID cannot be empty.";

        if (string.IsNullOrWhiteSpace(request.HotelCode))
            return "Hotel code cannot be empty.";

        if (request.CheckInDate == default)
            return "Invalid check-in date.";

        if (request.Nights < 1 || request.Nights > 30)
            return "Number of nights must be between 1 and 30.";

        if (request.RoomType != "Standard" &&
            request.RoomType != "Deluxe")
            return "Room type must be Standard or Deluxe.";

        if (request.TotalAmount <= 0)
            return "Booking amount must be greater than zero.";

        if (request.TotalAmount > 100000)
            return "Booking amount cannot exceed INR 100000.";

        if (decimal.Round(request.TotalAmount, 2) != request.TotalAmount)
            return "Booking amount cannot have more than 2 decimal places.";

        return "";
    }

    public void DisplayHistory()
    {
        Console.WriteLine("\n========== BOOKING HISTORY ==========");

        if (bookingHistory.Count == 0)
        {
            Console.WriteLine("No successful bookings found.");
            return;
        }

        foreach (BookingHistory booking in bookingHistory)
        {
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Employee ID : {booking.EmployeeId}");
            Console.WriteLine($"Hotel Code  : {booking.HotelCode}");
            Console.WriteLine($"Check-in    : {booking.CheckInDate:dd-MM-yyyy}");
            Console.WriteLine($"Check-out   : {booking.CheckOutDate:dd-MM-yyyy}");
            Console.WriteLine($"Nights      : {booking.Nights}");
            Console.WriteLine($"Room Type   : {booking.RoomType}");
            Console.WriteLine($"Amount      : INR {booking.Amount:F2}");
            Console.WriteLine($"Reference   : {booking.ReservationReference}");
        }
    }
}