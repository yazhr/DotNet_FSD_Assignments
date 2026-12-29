
using EquipWatch.Models;

namespace EquipWatch.Interfaces;

public interface IEquipmentSubject
{
    bool Subscribe(string equipmentId, IEquipmentObserver observer);

    bool Unsubscribe(string equipmentId, IEquipmentObserver observer);

    void ChangeStatus(string equipmentId, EquipmentStatus newStatus);
}
