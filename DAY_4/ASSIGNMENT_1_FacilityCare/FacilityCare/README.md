# FacilityCare – Centralized Facility Configuration Management

## 1. Project Overview

FacilityCare is a C# .NET 10 console-based application developed using the **Singleton Design Pattern**.

The application manages centralized facility configuration details such as facility name, maximum visitor capacity, maintenance mode, and security desk extension.

The main objective is to ensure that all facility modules access and share a single configuration object.

## 2. Problem Statement

In a facility management system, different modules such as Visitor Management, Maintenance, and Security need access to common configuration information.

Creating separate configuration objects for each module may result in inconsistent data.

To avoid this problem, the Singleton Design Pattern is implemented to maintain a single shared configuration instance throughout the application.

## 3. Technologies Used

- Programming Language: C#
- Framework: .NET 10
- Application Type: Console Application
- IDE: Visual Studio Code
- Design Pattern: Singleton Design Pattern
- Thread Safety: Lazy<T>
- Version Control: Git and GitHub

## 4. Project Structure

The application is organized into separate folders based on responsibilities.

```text
FacilityCare
│
├── Models
│   └── FacilityConfiguration.cs
│
├── Modules
│   ├── VisitorManagement.cs
│   ├── MaintenanceModule.cs
│   └── SecurityModule.cs
│
├── Services
│   └── ConfigurationService.cs
│
├── Program.cs
├── FacilityCare.csproj
└── README.md
```

## 5. Initial Facility Configuration

The application starts with the following default configuration:

| Configuration | Initial Value |
|---|---|
| Facility Name | Harmony Business Park |
| Maximum Visitor Capacity | 150 |
| Maintenance Mode | Disabled |
| Security Desk Extension | 101 |

## 6. Singleton Design Pattern Implementation

The Singleton Design Pattern ensures that only one instance of the FacilityConfiguration class is created and shared across the application.

### Key implementation concepts

**Private Constructor**

Prevents other classes from directly creating new objects of the configuration class.

**Static Instance**

Provides a single shared instance that can be accessed throughout the application.

**Lazy Initialization**

Creates the instance only when it is first requested.

**Thread Safety**

Uses `Lazy<T>` with `LazyThreadSafetyMode.ExecutionAndPublication` to ensure safe initialization when multiple threads request the instance simultaneously.

**Shared Object Reference**

The Visitor Management, Maintenance, and Security modules all access the same configuration object.

## 7. Module Responsibilities

### Facility Configuration

- Stores common facility information.
- Maintains visitor capacity.
- Maintains maintenance mode.
- Provides configuration details to other modules.

### Visitor Management

- Displays visitor capacity.
- Checks maintenance mode.
- Shows whether new visitor registration is available or unavailable.

### Maintenance Module

- Enables maintenance mode.
- Disables maintenance mode.
- Updates the shared configuration.

### Security Module

- Displays the security desk extension.
- Reads the current maintenance status.
- Accesses the shared facility configuration.

### Configuration Service

- Displays facility configuration.
- Validates visitor capacity.
- Updates visitor capacity.
- Updates maintenance mode.

## 8. System Architecture

The following diagram represents the relationship between the Singleton configuration and the application modules.

```mermaid
classDiagram
    class FacilityConfiguration {
        -FacilityConfiguration()
        -Lazy~FacilityConfiguration~ instance
        +Instance
        +FacilityName
        +MaximumVisitorCapacity
        +MaintenanceMode
        +SecurityDeskExtension
        +UpdateVisitorCapacity()
        +UpdateMaintenanceMode()
    }

    class ConfigurationService
    class VisitorManagement
    class MaintenanceModule
    class SecurityModule

    ConfigurationService --> FacilityConfiguration
    VisitorManagement --> FacilityConfiguration
    MaintenanceModule --> FacilityConfiguration
    SecurityModule --> FacilityConfiguration
```

All modules access the same FacilityConfiguration instance instead of creating separate configuration objects.

## 9. Application Execution Screenshots

The following screenshots demonstrate the actual execution and functionality of the FacilityCare application.

> Save your actual console screenshots inside the `Screenshots` folder using the exact filenames shown below.

### 9.1 Project Execution

<img width="846" height="337" alt="image" src="https://github.com/user-attachments/assets/daed84b9-918d-42b6-8075-4b2cfc389904" />

### 9.2 Display Facility Configuration

<img width="497" height="192" alt="image" src="https://github.com/user-attachments/assets/712251a1-6516-44c7-815e-f386e13dacc9" />

### 9.3 Change Maximum Visitor Capacity

<img width="467" height="285" alt="image" src="https://github.com/user-attachments/assets/2184eea4-57c4-4a2c-a2e8-a6713a3c92d1" />

### 9.4 Invalid Capacity Validation

<img width="566" height="287" alt="image" src="https://github.com/user-attachments/assets/2087a41e-f7f6-43bf-9ab3-c4dcde5f5bbd" />
<img width="522" height="287" alt="image" src="https://github.com/user-attachments/assets/4ff501d4-8ffe-4b86-875e-f41de8e45476" />

### 9.5 Enable Maintenance Mode

<img width="407" height="132" alt="image" src="https://github.com/user-attachments/assets/85563f22-e8fc-4706-9eff-49a2fa16605e" />

### 9.6 Visitor Management Status

<img width="405" height="300" alt="image" src="https://github.com/user-attachments/assets/12fba456-ec1a-400d-bfcf-1ba34f179ded" />

### 9.7 Security Status

<img width="401" height="298" alt="image" src="https://github.com/user-attachments/assets/44409b8b-f738-4252-b495-5b9280d87354" />

### 9.8 Disable Maintenance Mode

<img width="446" height="731" alt="image" src="https://github.com/user-attachments/assets/1d945e7b-4bd9-4b49-bfc2-27185525fc78" />

### 9.9 Singleton Identity and Concurrent Access Verification

<img width="527" height="838" alt="image" src="https://github.com/user-attachments/assets/c877351d-d6b5-406e-9e3b-968162d7a1f0" />

### 9.10 Invalid Menu Choice

<img width="571" height="216" alt="image" src="https://github.com/user-attachments/assets/cc0db04d-6f54-4efa-9146-9bc6962a280f" />

### 9.11 Application Exit

<img width="432" height="230" alt="image" src="https://github.com/user-attachments/assets/1f0475de-578c-4464-aa6f-c9052d72cfe7" />

## 10. Acceptance Test Cases

The following test cases are used to verify the application functionality.

| Test ID | Test Scenario | Expected Result |
|---|---|---|
| S01 | Display initial configuration | Default values displayed |
| S02 | Verify shared module identity | All modules share one instance |
| S03 | Update visitor capacity to 200 | Capacity updated successfully |
| S04 | Enable maintenance mode | Maintenance enabled |
| S05 | Disable maintenance mode | Maintenance disabled |
| S06 | Enter capacity 0 or 501 | Invalid capacity rejected |
| S07 | Perform 20 concurrent instance requests | All requests return the same instance |
| S08 | Enter an invalid menu option | Invalid choice message displayed |

## 11. Validation and Thread Safety

Visitor capacity is restricted to values between 1 and 500.

Invalid capacity values are rejected without modifying the existing configuration.

Thread safety is verified by creating 20 concurrent requests for the Singleton instance.

The application uses `ReferenceEquals()` to verify that all concurrent requests and the three facility modules reference the same object.

## 12. Advantages of Singleton Pattern

- Ensures a single shared configuration instance.
- Prevents unnecessary object creation.
- Maintains consistent configuration values.
- Supports centralized updates.
- Provides thread-safe initialization.
- Makes shared configuration accessible across different modules.

## 13. Limitations

The Singleton instance is shared within a single application process.

If multiple independent application processes are running, each process can create its own Singleton instance.

Therefore, Singleton alone does not provide shared configuration across multiple processes or different machines.

## 14. How to Run the Application

Open the project folder in Visual Studio Code.

Open the terminal and execute the following commands:

```powershell
dotnet restore
dotnet build
dotnet run
```

<img width="757" height="440" alt="image" src="https://github.com/user-attachments/assets/4e1d6ffb-3bc8-47d2-8556-baadae6db3b8" />

The FacilityCare console application will start and display its interactive interface.

## 15. Conclusion

The FacilityCare application demonstrates the practical implementation of the Singleton Design Pattern using C# and .NET 10.

It provides centralized facility configuration management and ensures that Visitor Management, Maintenance, and Security modules share the same configuration instance.

The implementation also demonstrates lazy initialization, thread safety, input validation, and concurrent access verification.

This project helped demonstrate how the Singleton Design Pattern can be applied to maintain consistent shared data in a real-world facility management application.
