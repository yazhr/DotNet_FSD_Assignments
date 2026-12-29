
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class AuditDepartmentObserver : IEquipmentObserver
{
    private readonly List<string> _history = new();

    public string ObserverName => "Audit Department";

    public IReadOnlyList<string> History => _history.AsReadOnly();

    public void OnStatusChanged(
        Equipment equipment,
        EquipmentStatus oldStatus,
        EquipmentStatus newStatus)
    {
        string record =
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | " +
            $"{equipment.EquipmentId} | {equipment.EquipmentName} | " +
            $"{oldStatus} -> {newStatus}";

        _history.Add(record);

        Console.WriteLine($"[AUDIT] {record}");
    }
}
