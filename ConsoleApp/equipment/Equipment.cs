namespace ConsoleApp.equipment;
using ConsoleApp.equipment.enums;

public class Equipment
{
    private static int Count { get; set; }
    private int Id { get; }

    public string Name { get; protected set; }
    public string Description { get; protected set; }
    public EStatus Status { get; protected set; }
    
    public Equipment()
    {
        Id = Count++;
        Name = $"Equipment {Id}";
        Status = EStatus.Available;
        Description = "";
    }

    public int GetId()
    {
        return Id;
    }

    public void SetStatus(EStatus status)
    {
        Status = status;
    }
}