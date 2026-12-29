# TravelDesk – Hotel Booking Integration Using Adapter Design Pattern

## 1. Project Overview

TravelDesk is a console-based hotel booking application developed using C# and .NET 10.

The application supports two hotel booking providers:

- Internal Hotel Provider
- Legacy Hotel Provider

Both providers are accessed through a common booking interface. The Adapter Design Pattern is used to integrate the legacy provider without modifying its existing implementation.

## 2. Technologies Used

- C#
- .NET 10
- Object-Oriented Programming
- Adapter Design Pattern
- Visual Studio Code
- Windows PowerShell

## 3. Project Structure

```text
TravelDesk
│
├── Models
│   ├── BookingRequest.cs
│   ├── BookingResponse.cs
│   └── BookingHistory.cs
│
├── Interfaces
│   └── IHotelBookingProvider.cs
│
├── Providers
│   ├── InternalHotelProvider.cs
│   └── LegacyHotelProvider.cs
│
├── Adapters
│   └── LegacyHotelAdapter.cs
│
├── Services
│   └── BookingService.cs
│
├── Screenshots
│
├── Program.cs
├── TravelDesk.csproj
└── README.md
```

## 4. Design Pattern Used – Adapter Pattern

The Adapter Design Pattern allows two systems with different interfaces to work together.

In this project:

- `IHotelBookingProvider` defines the common booking interface.
- `InternalHotelProvider` directly implements the interface.
- `LegacyHotelProvider` uses its own existing request and response format.
- `LegacyHotelAdapter` converts the common booking request into the legacy format and converts the legacy response into the common response.
- `BookingService` handles validation and booking history.

The legacy provider's public contract is not modified.

## 5. Architecture Diagram

```text
                TravelDesk Application
                         |
                         |
                Booking Service
                         |
                         |
              IHotelBookingProvider
                    /        \
                   /          \
                  /            \
     Internal Hotel Provider   Legacy Hotel Adapter
                                      |
                                      |
                              Legacy Hotel Provider
```

## 6. Application Features

1. Internal Hotel Booking
2. Legacy Hotel Booking
3. Booking History
4. Input Validation
5. Hotel Availability Checking
6. Reservation Reference Generation
7. Legacy Request and Response Conversion
8. Successful Booking History Management

## 7. Booking Validation

The application validates:

- Employee ID cannot be empty.
- Hotel code cannot be empty.
- Check-in date must follow `yyyy-MM-dd`.
- Number of nights must be between 1 and 30.
- Room type must be Standard or Deluxe.
- Booking amount must be positive.
- Maximum booking amount is INR 100,000.
- Booking amount cannot contain more than two decimal places.

## 8. Legacy Provider Conversion

The adapter performs the following conversions:

| Common Application Format | Legacy Provider Format |
|---|---|
| Employee ID | Customer Reference |
| Hotel Code | Property Reference |
| yyyy-MM-dd | yyyyMMdd |
| Standard | STD |
| Deluxe | DLX |
| INR amount | Amount in Paise |

The legacy result codes are converted into readable booking responses:

| Result Code | Meaning |
|---|---|
| 0 | Booking Successful |
| 1 | Hotel Unavailable |
| 2 | Invalid Booking Details |

## 9. Hotel Provider Rules

- H101 supports successful legacy bookings when the request is valid.
- H102 always returns an unavailable response.
- Unknown hotel codes return an invalid response.
- Unsupported room classes return an invalid response.
- Failed bookings are not stored in booking history.

## 10. Application Execution

### Build the Application

```powershell
dotnet build
```

### Run the Application

```powershell
dotnet run
```

## 11. Application Screenshots

### Screenshot 01 – Project Structure

Paste the screenshot showing the complete TravelDesk folder structure here.

![Project Structure](Screenshots/01_Project_Structure.png)

### Screenshot 02 – Application Execution

Paste the screenshot showing the application menu after running the project.

![Application Execution](Screenshots/02_Application_Execution.png)

### Screenshot 03 – Internal Hotel Booking

Paste the screenshot showing a successful internal hotel booking.

![Internal Hotel Booking](Screenshots/03_Internal_Hotel_Booking.png)

### Screenshot 04 – Legacy Hotel Booking

Paste the screenshot showing a successful legacy hotel booking.

![Legacy Hotel Booking](Screenshots/04_Legacy_Hotel_Booking.png)

### Screenshot 05 – Legacy Request Diagnostics

Paste the screenshot showing the converted legacy request values, including dates, room class, and paise.

![Legacy Request Diagnostics](Screenshots/05_Legacy_Request_Diagnostics.png)

### Screenshot 06 – Hotel Unavailable

Paste the screenshot showing the unavailable response for hotel H102.

![Hotel Unavailable](Screenshots/06_Hotel_Unavailable.png)

### Screenshot 07 – Invalid Booking Details

Paste the screenshot showing validation or invalid hotel details.

![Invalid Booking Details](Screenshots/07_Invalid_Booking_Details.png)

### Screenshot 08 – Booking History

Paste the screenshot showing successful bookings in the booking history.

![Booking History](Screenshots/08_Booking_History.png)

### Screenshot 09 – Application Exit

Paste the screenshot showing the application exit message.

![Application Exit](Screenshots/09_Application_Exit.png)

## 12. Test Cases

| Test ID | Test Scenario | Expected Result |
|---|---|---|
| A01 | Internal hotel booking | Booking successful |
| A02 | Legacy booking with H101 | Booking successful |
| A03 | Legacy booking with H102 | Hotel unavailable |
| A04 | Empty employee ID | Validation error |
| A05 | Invalid hotel code | Invalid booking details |
| A06 | Invalid number of nights | Validation error |
| A07 | Unsupported room type | Validation error |
| A08 | Legacy date and paise conversion | Correct converted values |
| A09 | Booking history | Only successful bookings displayed |
| A10 | Invalid booking amount | Validation error |

## 13. Advantages

- Integrates systems with different interfaces.
- Avoids modifying the existing legacy provider.
- Provides a common booking workflow.
- Improves code reusability.
- Makes it easier to add additional hotel providers.
- Separates booking validation from provider integration.

## 14. Conclusion

The TravelDesk application demonstrates the Adapter Design Pattern by integrating an internal hotel provider and a legacy hotel provider through a common interface.

The adapter handles the differences in request and response formats while keeping the legacy provider unchanged. The application also provides booking validation, availability checking, reservation references, and successful booking history management.

**Project Status:** Implementation completed; final testing and screenshot documentation to be verified.