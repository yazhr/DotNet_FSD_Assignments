
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class FailingObserver : IEquipmentObserver
{
    public string ObserverName => "Failing Observer";

    public void OnStatusChanged(
        Equipment equipment,
        EquipmentStatus oldStatus,
        EquipmentStatus newStatus)
    {
        throw new InvalidOperationException(
            "Simulated observer failure.");
    }
}
