
using System;
using FacilityCare.Models;

namespace FacilityCare.Modules
{
    public class MaintenanceModule
    {
        public FacilityConfiguration GetConfiguration()
        {
            return FacilityConfiguration.Instance;
        }

        public void DisplayStatus()
        {
            var config = FacilityConfiguration.Instance;

            Console.WriteLine("\n========== MAINTENANCE MODULE ==========");
            Console.WriteLine($"Facility Name : {config.FacilityName}");
            Console.WriteLine(
                $"Maintenance Mode : {(config.MaintenanceMode ? "ENABLED" : "DISABLED")}"
            );
            Console.WriteLine("========================================");
        }

        public void EnableMaintenance()
        {
            FacilityConfiguration.Instance.UpdateMaintenanceMode(true);
            Console.WriteLine("Maintenance mode enabled successfully.");
        }

        public void DisableMaintenance()
        {
            FacilityConfiguration.Instance.UpdateMaintenanceMode(false);
            Console.WriteLine("Maintenance mode disabled successfully.");
        }
    }
}
