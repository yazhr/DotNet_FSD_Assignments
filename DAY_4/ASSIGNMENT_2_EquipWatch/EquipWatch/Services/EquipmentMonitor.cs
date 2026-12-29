    
using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Services;

public class EquipmentMonitor : IEquipmentSubject
{
    private readonly Dictionary<string, Equipment> _equipment = new();

    private readonly Dictionary<string, List<IEquipmentObserver>>
        _subscriptions = new();

    public EquipmentMonitor()
    {
        AddEquipment(new Equipment("EQ101", "Hydraulic Press"));
        AddEquipment(new Equipment("EQ102", "Packaging Conveyor"));
    }

    private void AddEquipment(Equipment equipment)
    {
        _equipment[equipment.EquipmentId] = equipment;
        _subscriptions[equipment.EquipmentId] = new List<IEquipmentObserver>();
    }

    public IReadOnlyCollection<Equipment> GetAllEquipment()
    {
        return _equipment.Values.ToList().AsReadOnly();
    }

    public Equipment? GetEquipment(string equipmentId)
    {
        _equipment.TryGetValue(equipmentId, out Equipment? equipment);
        return equipment;
    }

    public bool Subscribe(
        string equipmentId,
        IEquipmentObserver observer)
    {
        if (!_subscriptions.TryGetValue(equipmentId, out var observers))
        {
            Console.WriteLine("Equipment ID not found.");
            return false;
        }

        if (observers.Any(o =>
            o.GetType() == observer.GetType()))
        {
            Console.WriteLine(
                $"{observer.ObserverName} is already subscribed to {equipmentId}.");
            return false;
        }

        observers.Add(observer);

        Console.WriteLine(
            $"{observer.ObserverName} subscribed successfully to {equipmentId}.");

        return true;
    }

    public bool Unsubscribe(
        string equipmentId,
        IEquipmentObserver observer)
    {
        if (!_subscriptions.TryGetValue(equipmentId, out var observers))
        {
            Console.WriteLine("Equipment ID not found.");
            return false;
        }

        IEquipmentObserver? existing = observers.FirstOrDefault(
            o => o.GetType() == observer.GetType());

        if (existing == null)
        {
            Console.WriteLine(
                $"{observer.ObserverName} is not subscribed to {equipmentId}.");
            return false;
        }

        observers.Remove(existing);

        Console.WriteLine(
            $"{observer.ObserverName} unsubscribed successfully from {equipmentId}.");

        return true;
    }

    public void ChangeStatus(
        string equipmentId,
        EquipmentStatus newStatus)
    {
        if (!_equipment.TryGetValue(equipmentId, out Equipment? equipment))
        {
            Console.WriteLine("Equipment ID not found.");
            return;
        }

        if (!Enum.IsDefined(typeof(EquipmentStatus), newStatus))
        {
            Console.WriteLine("Invalid equipment status.");
            return;
        }

        EquipmentStatus oldStatus = equipment.Status;

        if (oldStatus == newStatus)
        {
            Console.WriteLine(
                $"No change detected. {equipmentId} is already {newStatus}.");
            return;
        }

        equipment.Status = newStatus;

        Console.WriteLine(
            $"\nEquipment {equipmentId} status changed: {oldStatus} -> {newStatus}");

        NotifyObservers(equipment, oldStatus, newStatus);
    }

    private void NotifyObservers(
        Equipment equipment,
        EquipmentStatus oldStatus,
        EquipmentStatus newStatus)
    {
        if (!_subscriptions.TryGetValue(
            equipment.EquipmentId, out var observers))
        {
            return;
        }

        // Use a snapshot so changes to subscriptions during notification
        // do not affect the current notification cycle.
        foreach (IEquipmentObserver observer in observers.ToList())
        {
            try
            {
                observer.OnStatusChanged(
                    equipment, oldStatus, newStatus);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"[OBSERVER ERROR] {observer.ObserverName}: {ex.Message}");

                // Continue notifying the remaining observers.
            }
        }
    }

    public void DisplaySubscriptions()
    {
        Console.WriteLine("\n========== OBSERVER SUBSCRIPTIONS ==========");

        foreach (var item in _subscriptions)
        {
            Console.WriteLine($"\nEquipment: {item.Key}");

            if (item.Value.Count == 0)
            {
                Console.WriteLine("No observers subscribed.");
                continue;
            }

            foreach (var observer in item.Value)
            {
                Console.WriteLine($"- {observer.ObserverName}");
            }
        }

        Console.WriteLine("============================================");
    }

    public void DemonstrateObserverFailure(
        string equipmentId,
        IEquipmentObserver failingObserver)
    {
        if (!_subscriptions.ContainsKey(equipmentId))
        {
            Console.WriteLine("Equipment ID not found.");
            return;
        }

        Console.WriteLine(
            "\nDemonstrating observer failure. " +
            "The failing observer will be removed after this test.");

        bool added = Subscribe(equipmentId, failingObserver);

        if (!added)
        {
            Console.WriteLine("Could not add failing observer.");
            return;
        }

        Equipment? equipment = GetEquipment(equipmentId);

        if (equipment == null)
        {
            Unsubscribe(equipmentId, failingObserver);
            return;
        }

        EquipmentStatus nextStatus =
            equipment.Status == EquipmentStatus.Warning
                ? EquipmentStatus.Running
                : EquipmentStatus.Warning;

        ChangeStatus(equipmentId, nextStatus);

        Unsubscribe(equipmentId, failingObserver);

        Console.WriteLine(
            "Failure demonstration completed. " +
            "Other observers were allowed to continue.");
    }
}
