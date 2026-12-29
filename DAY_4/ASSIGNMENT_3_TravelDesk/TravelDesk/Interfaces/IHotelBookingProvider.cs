using TravelDesk.Models;

namespace TravelDesk.Interfaces;

public interface IHotelBookingProvider
{
    BookingResponse BookHotel(BookingRequest request);
}