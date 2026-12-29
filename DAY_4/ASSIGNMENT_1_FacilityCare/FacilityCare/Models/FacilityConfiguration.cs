
using System;

namespace FacilityCare.Models
{
    public sealed class FacilityConfiguration
    {
        private static readonly Lazy<FacilityConfiguration> _instance =
            new Lazy<FacilityConfiguration>(
                () => new FacilityConfiguration(),
                LazyThreadSafetyMode.ExecutionAndPublication
            );

        public static FacilityConfiguration Instance => _instance.Value;

        public string FacilityName { get; } = "Harmony Business Park";

        public int MaximumVisitorCapacity { get; private set; } = 150;

        public bool MaintenanceMode { get; private set; } = false;

        public int SecurityDeskExtension { get; } = 101;

        private FacilityConfiguration()
        {
        }

        public bool UpdateVisitorCapacity(int capacity)
        {
            if (capacity < 1 || capacity > 500)
            {
                return false;
            }

            MaximumVisitorCapacity = capacity;
            return true;
        }

        public void UpdateMaintenanceMode(bool enabled)
        {
            MaintenanceMode = enabled;
        }

        public void DisplayConfiguration()
        {
            Console.WriteLine("\n========== FACILITY CONFIGURATION ==========");
            Console.WriteLine($"Facility Name            : {FacilityName}");
            Console.WriteLine($"Maximum Visitor Capacity : {MaximumVisitorCapacity}");
            Console.WriteLine($"Maintenance Mode         : {(MaintenanceMode ? "Enabled" : "Disabled")}");
            Console.WriteLine($"Security Desk Extension  : {SecurityDeskExtension}");
            Console.WriteLine("============================================");
        }
    }
}
