
using System;
using FacilityCare.Models;

namespace FacilityCare.Modules
{
    public class VisitorManagement
    {
        public FacilityConfiguration GetConfiguration()
        {
            return FacilityConfiguration.Instance;
        }

        public void DisplayStatus()
        {
            var config = FacilityConfiguration.Instance;

            Console.WriteLine("\n========== VISITOR MANAGEMENT ==========");
            Console.WriteLine($"Facility Name : {config.FacilityName}");
            Console.WriteLine($"Visitor Capacity : {config.MaximumVisitorCapacity}");

            if (config.MaintenanceMode)
            {
                Console.WriteLine("New Visitor Registration : UNAVAILABLE");
            }
            else
            {
                Console.WriteLine("New Visitor Registration : AVAILABLE");
            }

            Console.WriteLine("========================================");
        }
    }
}
