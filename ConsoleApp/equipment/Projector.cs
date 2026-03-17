namespace ConsoleApp.equipment;
using ConsoleApp.equipment.enums;

public class Projector : Equipment
{
    public int Power {get; private set;}
    public EConnectionType ConnectionType {get; private set;}

    public Projector(string name, string description, EStatus status, 
        int power, EConnectionType conType)
    {
        Name = name;
        Description = description;
        Status = status;
        Power = power;
        ConnectionType = conType;
    }
}