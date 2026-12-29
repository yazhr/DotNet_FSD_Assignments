
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class ProductionDashboardObserver : IEquipmentObserver
{
    public string ObserverName => "Production Dashboard";

    public void OnStatusChanged(
        Equipment equipment,
        EquipmentStatus oldStatus,
        EquipmentStatus newStatus)
    {
        Console.WriteLine(
            $"[PRODUCTION DASHBOARD] {equipment.EquipmentId} - " +
            $"{equipment.EquipmentName}: {oldStatus} -> {newStatus}");
    }
}
