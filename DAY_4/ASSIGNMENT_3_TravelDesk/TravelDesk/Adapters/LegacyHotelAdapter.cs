using TravelDesk.Interfaces;
using TravelDesk.Models;
using TravelDesk.Providers;

namespace TravelDesk.Adapters;

public class LegacyHotelAdapter : IHotelBookingProvider
{
    private readonly LegacyHotelProvider legacyProvider;

    public LegacyHotelAdapter()
    {
        legacyProvider = new LegacyHotelProvider();
    }

    public BookingResponse BookHotel(BookingRequest request)
    {
        DateTime checkOutDate = request.CheckInDate.AddDays(request.Nights);

        int amountInPaise = checked((int)(request.TotalAmount * 100));

        string roomClass = request.RoomType == "Standard"
            ? "STD"
            : request.RoomType == "Deluxe"
                ? "DLX"
                : request.RoomType;

        LegacyBookingRequest legacyRequest = new LegacyBookingRequest
        {
            CustomerReference = request.EmployeeId,
            PropertyReference = request.HotelCode,
            ArrivalDate = request.CheckInDate.ToString("yyyyMMdd"),
            DepartureDate = checkOutDate.ToString("yyyyMMdd"),
            RoomClass = roomClass,
            AmountInPaise = amountInPaise
        };

        LegacyBookingResponse legacyResponse = legacyProvider.Book(legacyRequest);

        return legacyResponse.ResultCode switch
        {
            0 => new BookingResponse
            {
                IsSuccess = true,
                ReservationReference = legacyResponse.ConfirmationNumber,
                AmountInINR = legacyResponse.ChargedPaise / 100m,
                Message = "Legacy hotel booking successful."
            },

            1 => new BookingResponse
            {
                IsSuccess = false,
                AmountInINR = 0,
                Message = "Hotel is currently unavailable."
            },

            _ => new BookingResponse
            {
                IsSuccess = false,
                AmountInINR = 0,
                Message = "Invalid hotel or booking details."
            }
        };
    }
}