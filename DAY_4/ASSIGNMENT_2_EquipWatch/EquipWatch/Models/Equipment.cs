
namespace EquipWatch.Models;

public enum EquipmentStatus
{
    Running,
    Warning,
    Stopped,
    UnderMaintenance
}

public class Equipment
{
    public string EquipmentId { get; }
    public string EquipmentName { get; }
    public EquipmentStatus Status { get; internal set; }

    public Equipment(string equipmentId, string equipmentName)
    {
        EquipmentId = equipmentId;
        EquipmentName = equipmentName;
        Status = EquipmentStatus.Running;
    }
}
