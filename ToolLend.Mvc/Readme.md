# ToolLend – Equipment Rental Portal

## 1. Project Overview

ToolLend is an ASP.NET Core MVC web application developed to manage equipment rental requests within an organization.

The application allows employees to view available equipment, search for equipment, check equipment details, and submit rental requests. It also calculates the total rental cost based on the selected equipment and rental duration.

This project uses in-memory data storage and does not require a database.

## 2. Technologies Used

- C#
- ASP.NET Core MVC
- .NET 10
- HTML
- CSS
- Bootstrap
- Razor Views
- Data Annotations for validation

## 3. Project Structure

```text
ToolLend.Mvc/
│
├── Controllers/
│   └── EquipmentController.cs
│
├── Models/
│   ├── Equipment.cs
│   └── RentalRequest.cs
│
├── Views/
│   └── Equipment/
│       ├── Index.cshtml
│       ├── Details.cshtml
│       ├── Rent.cshtml
│       └── Confirmation.cshtml
│
├── Program.cs
└── README.md
```

## 4. Equipment Details

The application contains the following sample equipment:

| ID  | Equipment Name         | Category     | Brand | Daily Cost |
| --- | ---------------------- | ------------ | ----- | ---------: |
| 201 | Digital Multimeter     | Testing      | Fluke |       ₹150 |
| 202 | Cordless Drill         | Power Tools  | Bosch |       ₹250 |
| 203 | Laser Distance Meter   | Measuring    | Leica |       ₹200 |
| 204 | Thermal Imaging Camera | Testing      | FLIR  |       ₹750 |
| 205 | Portable Projector     | Presentation | Epson |       ₹500 |

## 5. Application Features

### 5.1 Equipment Listing

- Displays all available equipment.
- Shows equipment ID, name, category, brand, and daily rental cost.
- Displays the application name and department using ViewBag and ViewData.

### 5.2 Search Equipment

- Allows users to search equipment by name.
- Supports case-insensitive searching.

### 5.3 Equipment Details

- Displays complete information about the selected equipment.
- Provides an option to proceed with renting the equipment.

### 5.4 Rent Equipment

- Allows employees to select equipment.
- Accepts employee name and email address.
- Allows rental duration between 1 and 7 days.

### 5.5 Form Validation

The application implements server-side validation using Data Annotations.

- Employee name is required and limited to 100 characters.
- Email address is required and must be valid.
- Rental days must be between 1 and 7.
- Equipment selection is required.

### 5.6 Rental Cost Calculation

The total rental cost is calculated using:

**Total Cost = Daily Rental Cost × Rental Days**

Example:

- Equipment: Digital Multimeter
- Daily Rental Cost: ₹150
- Rental Duration: 3 days
- Total Cost: ₹450

### 5.7 Rental Confirmation

After a successful rental request, the application displays:

- Equipment name
- Employee name
- Rental duration
- Total rental cost

## 6. Screenshots

### 6.1 Equipment Listing

<img width="1918" height="1078" alt="image" src="https://github.com/user-attachments/assets/eb96a2ef-1f64-4df1-8b77-68a3cee52f65" />

### 6.2 Search Equipment

<img width="1918" height="1078" alt="image" src="https://github.com/user-attachments/assets/fcca25cb-6d84-45d2-9bae-e14095b60422" />

### 6.3 Equipment Details

<img width="1918" height="1078" alt="image" src="https://github.com/user-attachments/assets/82da9b96-c0a0-4883-bf23-6d8e7475cca5" />

### 6.4 Rental Form

<img width="1918" height="1078" alt="image" src="https://github.com/user-attachments/assets/84e1cd6d-347c-44e9-910a-a360bbf6de2e" />

### 6.5 Invalid Employee Name

<img width="1918" height="1078" alt="image" src="https://github.com/user-attachments/assets/0ece9ae4-45a8-41ec-8d26-e2a03e5e4509" />

### 6.6 Invalid Email

<img width="1918" height="1072" alt="image" src="https://github.com/user-attachments/assets/e16d0bd5-c145-4944-bebd-c6e7a1c4c9f9" />

### 6.7 Invalid Rental Days

<img width="1918" height="1078" alt="image" src="https://github.com/user-attachments/assets/dc277b10-34be-47cc-9010-2eb7443d76eb" />
<img width="1917" height="1078" alt="image" src="https://github.com/user-attachments/assets/ae367f3f-f30c-46f0-a6a7-7adc7311e6e1" />

### 6.8 Rental Confirmation

<img width="1915" height="1077" alt="image" src="https://github.com/user-attachments/assets/019f03c6-c8f6-48f3-b51a-3634e3acc2c9" />

## 7. How to Run the Application

1. Open the `ToolLend.Mvc` solution in Visual Studio.
2. Set `ToolLend.Mvc` as the startup project.
3. Build the project.
4. Run the application using `Ctrl + F5`.
5. The Equipment Listing page will open in the browser.
6. Search for equipment, view its details, and submit a rental request.

## 8. Expected Output

The application successfully:

- Displays five equipment records.
- Searches equipment by name.
- Shows equipment details.
- Validates rental form inputs.
- Calculates rental costs.
- Displays rental confirmation after a successful request.

## 9. Conclusion

ToolLend – Equipment Rental Portal demonstrates the implementation of ASP.NET Core MVC concepts, including Models, Controllers, Razor Views, routing, ViewBag, ViewData, form handling, data validation, and cost calculation.

The application provides a simple and user-friendly equipment rental workflow using in-memory data storage.
