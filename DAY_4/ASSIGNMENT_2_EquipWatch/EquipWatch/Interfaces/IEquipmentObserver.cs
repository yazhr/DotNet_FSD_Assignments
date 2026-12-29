
using EquipWatch.Models;

namespace EquipWatch.Interfaces;

public interface IEquipmentObserver
{
    string ObserverName { get; }

    void OnStatusChanged(
        Equipment equipment,
        EquipmentStatus oldStatus,
        EquipmentStatus newStatus);
}
