
using ConsoleApp.equipment.enums;

namespace ConsoleApp.equipment;

public class Laptop : Equipment
{
    public string Cpu { get; private set; }
    public int RamGb {get; private set;}

    public Laptop(string name, string description, EStatus status,
                string cpu, int ramGb)
    {
        Name = name;
        Description = description;
        Status = status;
        Cpu = cpu;
        RamGb = ramGb;
    }
}