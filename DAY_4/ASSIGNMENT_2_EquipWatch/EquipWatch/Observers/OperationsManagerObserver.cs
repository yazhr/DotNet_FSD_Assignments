
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class OperationsManagerObserver : IEquipmentObserver
{
    public string ObserverName => "Operations Manager";

    public void OnStatusChanged(
        Equipment equipment,
        EquipmentStatus oldStatus,
        EquipmentStatus newStatus)
    {
        Console.WriteLine(
            $"[OPERATIONS MANAGER] Status update received for " +
            $"{equipment.EquipmentId}: {newStatus}");
    }
}
