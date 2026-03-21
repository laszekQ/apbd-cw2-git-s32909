namespace ConsoleApp.equipment;

public class EquipmentRepository : IEquipmentRepo
{
    private LinkedList<Equipment> Equipments { get; set; }

    public EquipmentRepository()
    {
        Equipments = new LinkedList<Equipment>();
    }

    public void AddEquipment(Equipment equipment)
    {
        Equipments.AddLast(equipment);
    }

    public void RemoveEquipment(Equipment equipment)
    {
        Equipments.Remove(equipment);
    }

    public Equipment? GetEquipment(int equipmentId)
    {
        foreach (var equipment in Equipments)
            if (equipment.Id == equipmentId)
                return equipment;
        return null;
    }
    
    public LinkedList<Equipment> GetEquipment()
    {
        return Equipments;
    }
}