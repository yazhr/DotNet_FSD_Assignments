
using System;
using FacilityCare.Models;

namespace FacilityCare.Services
{
    public class ConfigurationService
    {
        public void DisplayConfiguration()
        {
            FacilityConfiguration.Instance.DisplayConfiguration();
        }

        public bool ChangeVisitorCapacity(int capacity)
        {
            if (capacity < 1 || capacity > 500)
            {
                Console.WriteLine("Invalid capacity! Enter a value between 1 and 500.");
                return false;
            }

            FacilityConfiguration.Instance.UpdateVisitorCapacity(capacity);

            Console.WriteLine($"Visitor capacity successfully updated to {capacity}.");
            return true;
        }

        public void ChangeMaintenanceMode(bool enabled)
        {
            FacilityConfiguration.Instance.UpdateMaintenanceMode(enabled);

            Console.WriteLine(
                $"Maintenance mode is now {(enabled ? "ENABLED" : "DISABLED")}."
            );
        }
    }
}
