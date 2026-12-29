
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class MaintenanceTeamObserver : IEquipmentObserver
{
    public string ObserverName => "Maintenance Team";

    public void OnStatusChanged(
        Equipment equipment,
        EquipmentStatus oldStatus,
        EquipmentStatus newStatus)
    {
        if (newStatus == EquipmentStatus.Warning ||
            newStatus == EquipmentStatus.Stopped)
        {
            Console.WriteLine(
                $"[MAINTENANCE ALERT] {equipment.EquipmentId} - " +
                $"{equipment.EquipmentName}: {oldStatus} -> {newStatus}");
        }
    }
}
