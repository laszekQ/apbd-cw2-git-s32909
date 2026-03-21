namespace ConsoleApp.equipment;

public interface IEquipmentRepo
{
    public void AddEquipment(Equipment equipment);
    public void RemoveEquipment(Equipment equipment);
    public Equipment? GetEquipment(int equipmentId);
    public LinkedList<Equipment> GetEquipment();
}