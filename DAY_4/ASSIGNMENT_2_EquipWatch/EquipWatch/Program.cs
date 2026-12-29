
using EquipWatch.Interfaces;
using EquipWatch.Models;
using EquipWatch.Observers;
using EquipWatch.Services;

namespace EquipWatch;

internal class Program
{
    static void Main(string[] args)
    {
        EquipmentMonitor monitor = new EquipmentMonitor();

        // Create the observers.
        MaintenanceTeamObserver maintenance = new();
        ProductionDashboardObserver production = new();
        AuditDepartmentObserver audit = new();
        OperationsManagerObserver operations = new();
        FailingObserver failing = new();

        // Initially subscribe the three required observers to both machines.
        IEquipmentObserver[] initialObservers =
        {
            maintenance,
            production,
            audit
        };

        foreach (var equipment in monitor.GetAllEquipment())
        {
            foreach (var observer in initialObservers)
            {
                monitor.Subscribe(equipment.EquipmentId, observer);
            }
        }

        bool running = true;

        Console.WriteLine("==============================================");
        Console.WriteLine("          EQUIPWATCH MONITORING SYSTEM");
        Console.WriteLine("==============================================");

        while (running)
        {
            Console.WriteLine("\n================ MAIN MENU ==================");
            Console.WriteLine("1. Display Equipment Status");
            Console.WriteLine("2. Subscribe Observer");
            Console.WriteLine("3. Unsubscribe Observer");
            Console.WriteLine("4. Change Equipment Status");
            Console.WriteLine("5. Display Observer Subscriptions");
            Console.WriteLine("6. Display Audit History");
            Console.WriteLine("7. Demonstrate Observer Failure");
            Console.WriteLine("8. Exit");
            Console.WriteLine("=============================================");

            Console.Write("Enter your choice: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    DisplayEquipment(monitor);
                    break;

                case "2":
                    SubscribeObserver(
                        monitor,
                        maintenance,
                        production,
                        audit,
                        operations);
                    break;

                case "3":
                    UnsubscribeObserver(
                        monitor,
                        maintenance,
                        production,
                        audit,
                        operations);
                    break;

                case "4":
                    ChangeEquipmentStatus(monitor);
                    break;

                case "5":
                    monitor.DisplaySubscriptions();
                    break;

                case "6":
                    DisplayAuditHistory(audit);
                    break;

                case "7":
                    DemonstrateFailure(monitor, failing);
                    break;

                case "8":
                    running = false;
                    Console.WriteLine(
                        "\nThank you for using EquipWatch!");
                    break;

                default:
                    Console.WriteLine(
                        "Invalid menu choice! Enter a number between 1 and 8.");
                    break;
            }
        }
    }

    static void DisplayEquipment(EquipmentMonitor monitor)
    {
        Console.WriteLine("\n========== EQUIPMENT STATUS ==========");

        foreach (var equipment in monitor.GetAllEquipment())
        {
            Console.WriteLine(
                $"ID: {equipment.EquipmentId} | " +
                $"Name: {equipment.EquipmentName} | " +
                $"Status: {equipment.Status}");
        }

        Console.WriteLine("======================================");
    }

    static IEquipmentObserver? SelectObserver(
        string choice,
        MaintenanceTeamObserver maintenance,
        ProductionDashboardObserver production,
        AuditDepartmentObserver audit,
        OperationsManagerObserver operations)
    {
        return choice switch
        {
            "1" => maintenance,
            "2" => production,
            "3" => audit,
            "4" => operations,
            _ => null
        };
    }

    static void ShowObserverOptions()
    {
        Console.WriteLine("\nSelect Observer:");
        Console.WriteLine("1. Maintenance Team");
        Console.WriteLine("2. Production Dashboard");
        Console.WriteLine("3. Audit Department");
        Console.WriteLine("4. Operations Manager (Additional Observer)");
    }

    static void SubscribeObserver(
        EquipmentMonitor monitor,
        MaintenanceTeamObserver maintenance,
        ProductionDashboardObserver production,
        AuditDepartmentObserver audit,
        OperationsManagerObserver operations)
    {
        Console.Write("Enter Equipment ID (EQ101/EQ102): ");
        string equipmentId = Console.ReadLine()?.Trim().ToUpperInvariant()
            ?? "";

        ShowObserverOptions();

        Console.Write("Enter observer choice: ");
        string? observerChoice = Console.ReadLine();

        IEquipmentObserver? observer = SelectObserver(
            observerChoice ?? "",
            maintenance,
            production,
            audit,
            operations);

        if (observer == null)
        {
            Console.WriteLine("Invalid observer choice.");
            return;
        }

        monitor.Subscribe(equipmentId, observer);
    }

    static void UnsubscribeObserver(
        EquipmentMonitor monitor,
        MaintenanceTeamObserver maintenance,
        ProductionDashboardObserver production,
        AuditDepartmentObserver audit,
        OperationsManagerObserver operations)
    {
        Console.Write("Enter Equipment ID (EQ101/EQ102): ");
        string equipmentId = Console.ReadLine()?.Trim().ToUpperInvariant()
            ?? "";

        ShowObserverOptions();

        Console.Write("Enter observer choice: ");
        string? observerChoice = Console.ReadLine();

        IEquipmentObserver? observer = SelectObserver(
            observerChoice ?? "",
            maintenance,
            production,
            audit,
            operations);

        if (observer == null)
        {
            Console.WriteLine("Invalid observer choice.");
            return;
        }

        monitor.Unsubscribe(equipmentId, observer);
    }

    static void ChangeEquipmentStatus(EquipmentMonitor monitor)
    {
        Console.Write("Enter Equipment ID (EQ101/EQ102): ");
        string equipmentId = Console.ReadLine()?.Trim().ToUpperInvariant()
            ?? "";

        Console.WriteLine("\nAvailable Statuses:");
        Console.WriteLine("1. Running");
        Console.WriteLine("2. Warning");
        Console.WriteLine("3. Stopped");
        Console.WriteLine("4. Under Maintenance");

        Console.Write("Select new status: ");
        string? statusChoice = Console.ReadLine();

        EquipmentStatus? newStatus = statusChoice switch
        {
            "1" => EquipmentStatus.Running,
            "2" => EquipmentStatus.Warning,
            "3" => EquipmentStatus.Stopped,
            "4" => EquipmentStatus.UnderMaintenance,
            _ => null
        };

        if (newStatus == null)
        {
            Console.WriteLine("Invalid status choice.");
            return;
        }

        monitor.ChangeStatus(equipmentId, newStatus.Value);
    }

    static void DisplayAuditHistory(AuditDepartmentObserver audit)
    {
        Console.WriteLine("\n========== AUDIT HISTORY ==========");

        if (audit.History.Count == 0)
        {
            Console.WriteLine("No audit records available.");
        }
        else
        {
            foreach (string record in audit.History)
            {
                Console.WriteLine(record);
            }
        }

        Console.WriteLine("===================================");
    }

    static void DemonstrateFailure(
        EquipmentMonitor monitor,
        FailingObserver failing)
    {
        Console.Write("Enter Equipment ID (EQ101/EQ102): ");
        string equipmentId = Console.ReadLine()?.Trim().ToUpperInvariant()
            ?? "";

        monitor.DemonstrateObserverFailure(equipmentId, failing);
    }
}
