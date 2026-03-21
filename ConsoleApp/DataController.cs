using ConsoleApp.equipment;
using ConsoleApp.equipment.enums;
using ConsoleApp.users;
using ConsoleApp.users.enums;

namespace ConsoleApp;

public class DataController
{
    private IUserRepo UserRepo {get; set;}
    private IEquipmentRepo EquipRepo { get; set; }

    public DataController(IUserRepo userRepo, IEquipmentRepo equipRepo)
    {
        UserRepo = userRepo;
        EquipRepo = equipRepo;
    }

    public void AddUser(String firstName, String lastName, String type)
    {
        try
        {
            EUserTypes userType = (EUserTypes)Enum.Parse(typeof(EUserTypes), type);
            UserRepo.AddUser(firstName, lastName, userType);
        }
        catch (OverflowException ex)
        {
            Console.Error.WriteLine(ex.Message);
        }
    }

    public int GetUserId(String firstName, String lastName)
    {
        User? u = UserRepo.GetUser(firstName, lastName);
        if (u == null)
        {
            Console.Error.WriteLine("User not found: " + firstName + " " + lastName);
            return -1;
        }
        int id = u.Id;
        return id;
    }

    public void AddEquipment(String type, String name, String desc, String att1, String att2)
    {
        switch (type)
        {
            case "Camera":
                try
                {
                    int mp = Convert.ToInt32(att1);
                    EResolution resolution = (EResolution)Enum.Parse(typeof(EResolution), att2);
                    EquipRepo.AddEquipment(new Camera(name, desc, EStatus.Available, mp, resolution));
                }
                catch (OverflowException ex)
                {
                    Console.Error.WriteLine("Unregistered resolution: " + att2);
                }
                break;
            
            case "Laptop":
                int ram = Convert.ToInt32(att2);
                EquipRepo.AddEquipment(new Laptop(name, desc, EStatus.Available, att1, ram));
                break;
            
            case "Projector":
                try
                {
                    int power = Convert.ToInt32(att1);
                    EConnectionType connectionType = (EConnectionType)Enum.Parse(typeof(EConnectionType), att2);
                    EquipRepo.AddEquipment(new Projector(name, desc, EStatus.Available, power, connectionType));
                }
                catch (OverflowException ex)
                {
                    Console.Error.WriteLine("Unregistered connection type: " + att2);
                }

                break;
        }
    }

    public LinkedList<Equipment> GetEquipment()
    {
        return EquipRepo.GetEquipment();
    }

    public LinkedList<Equipment> GetAvailableEq()
    {
        LinkedList<Equipment> equipment = EquipRepo.GetEquipment();
        LinkedList<Equipment> availableEquipment = new LinkedList<Equipment>();
        
        foreach (Equipment e in equipment)
        {
            if(e.Status == EStatus.Available)
                availableEquipment.AddLast(e);
        }
        return availableEquipment;
    }

    public void MarkUnAvailable(int eId)
    {
        Equipment? e = EquipRepo.GetEquipment(eId);
        if (e == null)
        {
            Console.Error.WriteLine("Unregistered equipment: " + eId);
            return;
        }
        e.SetStatus(EStatus.Unavailable);
    }
}