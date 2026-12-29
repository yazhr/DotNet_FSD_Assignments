using TravelDesk.Interfaces;
using TravelDesk.Models;

namespace TravelDesk.Providers;

public class InternalHotelProvider : IHotelBookingProvider
{
    private static int reservationCounter = 1000;

    public BookingResponse BookHotel(BookingRequest request)
    {
        string reference = $"INT{++reservationCounter}";

        return new BookingResponse
        {
            IsSuccess = true,
            ReservationReference = reference,
            AmountInINR = request.TotalAmount,
            Message = "Internal hotel booking successful."
        };
    }
}