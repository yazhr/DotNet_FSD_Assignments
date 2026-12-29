
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FacilityCare.Models;
using FacilityCare.Modules;
using FacilityCare.Services;

namespace FacilityCare
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            ConfigurationService configurationService = new ConfigurationService();

            VisitorManagement visitorModule = new VisitorManagement();

            MaintenanceModule maintenanceModule = new MaintenanceModule();

            SecurityModule securityModule = new SecurityModule();

            bool running = true;

            Console.WriteLine("============================================");
            Console.WriteLine("       FACILITYCARE MANAGEMENT SYSTEM");
            Console.WriteLine("============================================");

            while (running)
            {
                Console.WriteLine("\n--------------- MAIN MENU ----------------");
                Console.WriteLine("1. Display Facility Configuration");
                Console.WriteLine("2. Change Maximum Visitor Capacity");
                Console.WriteLine("3. Enable / Disable Maintenance Mode");
                Console.WriteLine("4. Display Visitor Management Status");
                Console.WriteLine("5. Display Security Status");
                Console.WriteLine("6. Verify Shared Instance Identity");
                Console.WriteLine("7. Exit");
                Console.WriteLine("------------------------------------------");

                Console.Write("Enter your choice: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        configurationService.DisplayConfiguration();
                        break;

                    case "2":
                        Console.Write("Enter new visitor capacity: ");

                        if (int.TryParse(Console.ReadLine(), out int capacity))
                        {
                            configurationService.ChangeVisitorCapacity(capacity);
                        }
                        else
                        {
                            Console.WriteLine("Invalid input! Please enter a valid number.");
                        }
                        break;

                    case "3":
                        Console.WriteLine("\n1. Enable Maintenance Mode");
                        Console.WriteLine("2. Disable Maintenance Mode");

                        Console.Write("Enter your choice: ");

                        string? maintenanceChoice = Console.ReadLine();

                        if (maintenanceChoice == "1")
                        {
                            maintenanceModule.EnableMaintenance();
                        }
                        else if (maintenanceChoice == "2")
                        {
                            maintenanceModule.DisableMaintenance();
                        }
                        else
                        {
                            Console.WriteLine("Invalid maintenance option!");
                        }
                        break;

                    case "4":
                        visitorModule.DisplayStatus();
                        break;

                    case "5":
                        securityModule.DisplayStatus();
                        break;

                    case "6":
                        await VerifySharedInstanceIdentity(
                            visitorModule,
                            maintenanceModule,
                            securityModule
                        );
                        break;

                    case "7":
                        running = false;
                        Console.WriteLine("\nThank you for using FacilityCare!");
                        break;

                    default:
                        Console.WriteLine(
                            "Invalid menu option! Please select a number between 1 and 7."
                        );
                        break;
                }
            }
        }

        static async Task VerifySharedInstanceIdentity(
            VisitorManagement visitorModule,
            MaintenanceModule maintenanceModule,
            SecurityModule securityModule)
        {
            Console.WriteLine("\n========== SINGLETON IDENTITY TEST ==========");

            Console.WriteLine("Starting 20 concurrent instance requests...");

            const int taskCount = 20;

            using Barrier barrier = new Barrier(taskCount);

            Task<FacilityConfiguration>[] tasks =
                Enumerable.Range(1, taskCount)
                .Select(_ =>
                    Task.Factory.StartNew(
                        () =>
                        {
                            barrier.SignalAndWait();

                            return FacilityConfiguration.Instance;
                        },
                        CancellationToken.None,
                        TaskCreationOptions.LongRunning,
                        TaskScheduler.Default
                    )
                )
                .ToArray();

            FacilityConfiguration[] instances = await Task.WhenAll(tasks);

            FacilityConfiguration firstInstance = instances[0];

            bool allSame = instances.All(
                instance => ReferenceEquals(firstInstance, instance)
            );

            Console.WriteLine("\nConcurrent Access Results:");

            for (int i = 0; i < instances.Length; i++)
            {
                Console.WriteLine(
                    $"Task {i + 1:D2} : {(ReferenceEquals(firstInstance, instances[i]) ? "SAME INSTANCE" : "DIFFERENT INSTANCE")}"
                );
            }

            Console.WriteLine("\nChecking module references...");

            FacilityConfiguration visitorConfig =
                visitorModule.GetConfiguration();

            FacilityConfiguration maintenanceConfig =
                maintenanceModule.GetConfiguration();

            FacilityConfiguration securityConfig =
                securityModule.GetConfiguration();

            bool modulesSame =
                ReferenceEquals(visitorConfig, maintenanceConfig) &&
                ReferenceEquals(maintenanceConfig, securityConfig);

            Console.WriteLine(
                $"Visitor and Maintenance : {ReferenceEquals(visitorConfig, maintenanceConfig)}"
            );

            Console.WriteLine(
                $"Maintenance and Security : {ReferenceEquals(maintenanceConfig, securityConfig)}"
            );

            Console.WriteLine(
                $"Visitor and Security : {ReferenceEquals(visitorConfig, securityConfig)}"
            );

            Console.WriteLine("\n========== FINAL RESULT ==========");

            Console.WriteLine(
                $"20 Concurrent Requests : {(allSame ? "PASSED" : "FAILED")}"
            );

            Console.WriteLine(
                $"Three Modules Share One Object : {(modulesSame ? "PASSED" : "FAILED")}"
            );

            Console.WriteLine(
                $"Singleton Verification : {(allSame && modulesSame ? "SUCCESS" : "FAILED")}"
            );

            Console.WriteLine("==================================");
        }
    }
}
