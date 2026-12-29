namespace TravelDesk.Providers;

// Legacy provider contract. The adapter converts to and from this format.
public class LegacyBookingRequest
{
    public string CustomerReference { get; set; } = "";
    public string PropertyReference { get; set; } = "";
    public string ArrivalDate { get; set; } = "";
    public string DepartureDate { get; set; } = "";
    public string RoomClass { get; set; } = "";
    public int AmountInPaise { get; set; }
}

public class LegacyBookingResponse
{
    public int ResultCode { get; set; }
    public string ConfirmationNumber { get; set; } = "";
    public int ChargedPaise { get; set; }
}

public class LegacyHotelProvider
{
    private static int confirmationCounter = 5000;

    public LegacyBookingResponse Book(LegacyBookingRequest request)
    {
        Console.WriteLine("\n--- Legacy Provider Request Diagnostics ---");
        Console.WriteLine($"Customer Reference : {request.CustomerReference}");
        Console.WriteLine($"Property Reference : {request.PropertyReference}");
        Console.WriteLine($"Arrival Date       : {request.ArrivalDate}");
        Console.WriteLine($"Departure Date     : {request.DepartureDate}");
        Console.WriteLine($"Room Class         : {request.RoomClass}");
        Console.WriteLine($"Amount in Paise    : {request.AmountInPaise}");

        if (string.IsNullOrWhiteSpace(request.CustomerReference) ||
            string.IsNullOrWhiteSpace(request.PropertyReference) ||
            request.AmountInPaise <= 0)
        {
            return new LegacyBookingResponse { ResultCode = 2 };
        }

        if (request.RoomClass != "STD" && request.RoomClass != "DLX")
        {
            return new LegacyBookingResponse { ResultCode = 2 };
        }

        if (request.PropertyReference != "H101" &&
            request.PropertyReference != "H102")
        {
            return new LegacyBookingResponse { ResultCode = 2 };
        }

        if (request.PropertyReference == "H102")
        {
            return new LegacyBookingResponse { ResultCode = 1 };
        }

        return new LegacyBookingResponse
        {
            ResultCode = 0,
            ConfirmationNumber = $"LEG{++confirmationCounter}",
            ChargedPaise = request.AmountInPaise
        };
    }
}