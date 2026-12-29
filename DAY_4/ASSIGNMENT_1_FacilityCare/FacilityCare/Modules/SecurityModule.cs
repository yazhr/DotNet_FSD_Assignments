
using System;
using FacilityCare.Models;

namespace FacilityCare.Modules
{
    public class SecurityModule
    {
        public FacilityConfiguration GetConfiguration()
        {
            return FacilityConfiguration.Instance;
        }

        public void DisplayStatus()
        {
            var config = FacilityConfiguration.Instance;

            Console.WriteLine("\n========== SECURITY MODULE ==========");
            Console.WriteLine($"Facility Name : {config.FacilityName}");
            Console.WriteLine($"Security Desk Extension : {config.SecurityDeskExtension}");
            Console.WriteLine(
                $"Maintenance Mode : {(config.MaintenanceMode ? "ENABLED" : "DISABLED")}"
            );
            Console.WriteLine("=====================================");
        }
    }
}
