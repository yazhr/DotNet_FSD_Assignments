using TravelDesk.Adapters;
using TravelDesk.Interfaces;
using TravelDesk.Models;
using TravelDesk.Providers;
using TravelDesk.Services;

namespace TravelDesk;

class Program
{
    static readonly BookingService bookingService = new();

    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("       TRAVELDESK BOOKING SYSTEM");
            Console.WriteLine("==================================");
            Console.WriteLine("1. Internal Hotel Booking");
            Console.WriteLine("2. Legacy Hotel Booking");
            Console.WriteLine("3. Booking History");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateBooking(new InternalHotelProvider());
                    break;

                case "2":
                    CreateBooking(new LegacyHotelAdapter());
                    break;

                case "3":
                    bookingService.DisplayHistory();
                    break;

                case "4":
                    running = false;
                    Console.WriteLine("Thank you for using TravelDesk!");
                    break;

                default:
                    Console.WriteLine("Invalid menu choice. Try again.");
                    break;
            }
        }
    }

    static void CreateBooking(IHotelBookingProvider provider)
    {
        Console.WriteLine("\n========== HOTEL BOOKING ==========");

        BookingRequest request = new();

        Console.Write("Enter Employee ID: ");
        request.EmployeeId = Console.ReadLine() ?? "";

        Console.Write("Enter Hotel Code (H101 / H102): ");
        request.HotelCode = Console.ReadLine() ?? "";

        Console.Write("Enter Check-in Date (yyyy-MM-dd): ");
        string dateInput = Console.ReadLine() ?? "";

        if (!DateTime.TryParseExact(
            dateInput,
            "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out DateTime checkInDate))
        {
            Console.WriteLine("Invalid date format. Use yyyy-MM-dd.");
            return;
        }

        request.CheckInDate = checkInDate;

        Console.Write("Enter Number of Nights (1-30): ");
        if (!int.TryParse(Console.ReadLine(), out int nights))
        {
            Console.WriteLine("Invalid number of nights.");
            return;
        }

        request.Nights = nights;

        Console.Write("Enter Room Type (Standard / Deluxe): ");
        request.RoomType = Console.ReadLine() ?? "";

        Console.Write("Enter Total Amount in INR: ");
        if (!decimal.TryParse(
            Console.ReadLine(),
            System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.InvariantCulture,
            out decimal amount))
        {
            Console.WriteLine("Invalid amount.");
            return;
        }

        request.TotalAmount = amount;

        BookingResponse response =
            bookingService.CreateBooking(provider, request);

        Console.WriteLine("\n========== BOOKING RESULT ==========");

        if (response.IsSuccess)
        {
            Console.WriteLine("Booking Status : SUCCESS");
            Console.WriteLine($"Reference      : {response.ReservationReference}");
            Console.WriteLine($"Amount         : INR {response.AmountInINR:F2}");
        }
        else
        {
            Console.WriteLine("Booking Status : FAILED");
        }

        Console.WriteLine($"Message        : {response.Message}");
    }
}