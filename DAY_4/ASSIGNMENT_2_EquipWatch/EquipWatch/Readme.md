# EquipWatch – Equipment Status Monitoring System

## 1. Project Overview

EquipWatch is a C# .NET 10 console-based application developed using the **Observer Design Pattern**.

The application monitors equipment status and automatically notifies subscribed observers whenever an equipment status changes.

The system includes two equipment units and multiple observers, such as the Maintenance Team, Production Dashboard, and Audit Department.

The main objective is to demonstrate how multiple independent components can receive updates from a central publisher without tightly coupling them.

## 2. Problem Statement

In an industrial environment, equipment status changes need to be communicated to different departments.

For example, when a machine changes its status from Running to Warning, the Maintenance Team needs an alert, the Production Dashboard needs an update, and the Audit Department needs to record the change.

Managing these notifications manually can create unnecessary dependencies between components.

To solve this problem, the Observer Design Pattern is implemented. It allows observers to subscribe and unsubscribe dynamically and receive notifications automatically when equipment status changes.

## 3. Technologies Used

- Programming Language: C#
- Framework: .NET 10
- Application Type: Console Application
- IDE: Visual Studio Code
- Design Pattern: Observer Design Pattern
- Version Control: Git and GitHub

## 4. Project Structure

The application is organized into separate folders to maintain clean code and clear responsibilities.

```text
EquipWatch
│
├── Models
│   └── Equipment.cs
│
├── Interfaces
│   ├── IEquipmentObserver.cs
│   └── IEquipmentSubject.cs
│
├── Observers
│   ├── MaintenanceTeamObserver.cs
│   ├── ProductionDashboardObserver.cs
│   ├── AuditDepartmentObserver.cs
│   ├── OperationsManagerObserver.cs
│   └── FailingObserver.cs
│
├── Services
│   └── EquipmentMonitor.cs
│
├── Program.cs
├── EquipWatch.csproj
└── README.md
```

## 5. Initial Equipment Details

The application contains two equipment units with the following initial details.

| Equipment ID | Equipment Name | Initial Status |
|---|---|---|
| EQ101 | Hydraulic Press | Running |
| EQ102 | Packaging Conveyor | Running |

### Available Equipment Statuses

- Running
- Warning
- Stopped
- Under Maintenance

## 6. Observer Design Pattern Implementation

The Observer Design Pattern establishes a one-to-many relationship between a publisher and its subscribers.

In this application, the Equipment Monitor acts as the publisher, while the different departments act as observers.

### Main Components

**1. Equipment Monitor (Publisher)**

- Maintains equipment information.
- Manages observer subscriptions.
- Allows observers to subscribe and unsubscribe.
- Detects equipment status changes.
- Notifies subscribed observers automatically.

**2. Maintenance Team Observer**

- Receives notifications when equipment changes to Warning or Stopped.
- Does not generate alerts for other status changes.

**3. Production Dashboard Observer**

- Receives every actual equipment status change.
- Displays the updated equipment status.

**4. Audit Department Observer**

- Records every actual equipment status change.
- Maintains an audit history with timestamps.

**5. Operations Manager Observer**

- Acts as an additional observer.
- Receives status change notifications.
- Demonstrates that new observers can be added without modifying the publisher.

**6. Failing Observer**

- Intentionally generates an exception.
- Demonstrates that one observer failure does not stop notifications to other observers.

## 7. System Architecture

The following diagram represents the relationship between the Equipment Monitor and its observers.

```mermaid
classDiagram
    class IEquipmentSubject {
        <<interface>>
        +Subscribe()
        +Unsubscribe()
        +ChangeStatus()
    }

    class IEquipmentObserver {
        <<interface>>
        +ObserverName
        +OnStatusChanged()
    }

    class EquipmentMonitor {
        -equipment
        -subscriptions
        +Subscribe()
        +Unsubscribe()
        +ChangeStatus()
        +NotifyObservers()
    }

    class MaintenanceTeamObserver
    class ProductionDashboardObserver
    class AuditDepartmentObserver
    class OperationsManagerObserver
    class FailingObserver

    IEquipmentSubject <|.. EquipmentMonitor

    IEquipmentObserver <|.. MaintenanceTeamObserver
    IEquipmentObserver <|.. ProductionDashboardObserver
    IEquipmentObserver <|.. AuditDepartmentObserver
    IEquipmentObserver <|.. OperationsManagerObserver
    IEquipmentObserver <|.. FailingObserver

    EquipmentMonitor --> IEquipmentObserver : notifies
```

## 8. Key Functionalities

### Equipment Monitoring

The application displays the equipment ID, equipment name, and current status.

### Observer Subscription

Observers can be subscribed to individual equipment units at runtime.

The application prevents duplicate subscriptions.

### Observer Unsubscription

Observers can be independently unsubscribed from specific equipment units.

### Automatic Notifications

Whenever an equipment status changes, all subscribed observers are notified according to their responsibilities.

### Audit History

The Audit Department maintains a record of equipment status changes with timestamps.

### Failure Handling

If an observer throws an exception, the Equipment Monitor catches the exception and continues notifying the remaining observers.

### No Duplicate Notifications

If the equipment status is already equal to the requested status, no notification is generated.

## 9. Application Execution Screenshots

The following sections are reserved for actual application execution screenshots.

### 9.1 Project Execution and Main Menu

<img width="683" height="418" alt="image" src="https://github.com/user-attachments/assets/50d547e8-3985-4400-9dae-002f63ba0355" />

### 9.2 Display Equipment Status

<img width="532" height="308" alt="image" src="https://github.com/user-attachments/assets/98cce005-34fe-44fb-a335-befcbe9eaa4f" />

### 9.3 Subscribe Observer

<img width="516" height="382" alt="image" src="https://github.com/user-attachments/assets/db34f731-e42e-4715-add7-a992d2369325" />

### 9.4 Unsubscribe Observer

<img width="513" height="745" alt="image" src="https://github.com/user-attachments/assets/27380edb-d336-4350-a86f-e6318e6ac209" />

### 9.5 Change Equipment Status

<img width="686" height="467" alt="image" src="https://github.com/user-attachments/assets/be9b22cd-ad0c-412e-9ece-427795cbb724" />

### 9.6 Display Observer Subscriptions

<img width="450" height="443" alt="image" src="https://github.com/user-attachments/assets/21f54263-3d7a-49ec-baa1-d034054a55b8" />

### 9.7 Display Audit History

<img width="562" height="286" alt="image" src="https://github.com/user-attachments/assets/51279566-6440-4eef-81ed-650879a6543c" />

### 9.8 Demonstrate Observer Failure

<img width="717" height="417" alt="image" src="https://github.com/user-attachments/assets/c3c50c36-c7c7-443f-8de6-9978f1e97c4b" />

### 9.9 Final Equipment Status

<img width="493" height="301" alt="image" src="https://github.com/user-attachments/assets/7e67d5a9-6def-4999-b8e8-2ef38112ac4f" />

### 9.10 Invalid Menu Choice

<img width="495" height="227" alt="image" src="https://github.com/user-attachments/assets/59ae8d16-4ae6-450a-9e19-4d63ee912009" />

### 9.11 Application Exit

<img width="503" height="242" alt="image" src="https://github.com/user-attachments/assets/6478edca-2a9d-4494-aa3b-59f4d5f04aeb" />

## 10. Acceptance Test Cases

The following test scenarios are used to validate the application.

| Test ID | Test Scenario | Expected Result |
|---|---|---|
| O01 | Display initial equipment information | Both equipment units displayed as Running |
| O02 | Subscribe observers to equipment | Subscription successful |
| O03 | Subscribe the same observer again | Duplicate subscription rejected |
| O04 | Unsubscribe an observer | Observer removed successfully |
| O05 | Change equipment status | Appropriate observers notified |
| O06 | Change equipment to the same status | No notification generated |
| O07 | Enter an unknown equipment ID or invalid status | Invalid input handled |
| O08 | Verify audit history | Every actual status change recorded |
| O09 | Simulate an observer failure | Remaining observers continue receiving notifications |
| O10 | Add an additional observer | New observer receives notifications without publisher changes |

## 11. Validation and Error Handling

The application includes validation to ensure reliable operation.

- Unknown equipment IDs are rejected.
- Invalid equipment status selections are handled.
- Duplicate observer registrations are prevented.
- Unsubscribing an observer that is not registered is handled.
- Unchanged equipment statuses do not generate notifications.
- Observer exceptions are caught independently.
- Remaining observers continue receiving notifications even if one observer fails.

## 12. Advantages of Observer Design Pattern

- Reduces tight coupling between components.
- Supports automatic notifications.
- Allows dynamic subscription and unsubscription.
- Makes it easier to introduce additional observers.
- Separates responsibilities between different departments.
- Supports independent notification handling.
- Improves maintainability and extensibility.

## 13. Conclusion

The EquipWatch application demonstrates the practical implementation of the Observer Design Pattern using C# and .NET 10.

It provides a centralized equipment monitoring system in which multiple observers receive automatic notifications whenever equipment status changes.

The application also demonstrates dynamic subscriptions, duplicate prevention, audit history, additional observer integration, and exception handling.

This project helped demonstrate how the Observer Design Pattern can be used to build flexible and loosely coupled monitoring systems in real-world industrial applications.

## 14. How to Run the Application

Open the EquipWatch project folder in Visual Studio Code.

Open the integrated terminal and execute the following commands:

```powershell
dotnet restore
dotnet build
dotnet run
```

<img width="731" height="560" alt="image" src="https://github.com/user-attachments/assets/de20a01e-3975-41c5-af06-42276d1f3c52" />

The EquipWatch console application will start and display its interactive menu.
