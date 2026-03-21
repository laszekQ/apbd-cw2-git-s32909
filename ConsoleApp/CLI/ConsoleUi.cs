using ConsoleApp.equipment;

namespace ConsoleApp.CLI;

public static class ConsoleUi
{
    public static void PrintCommands()
    {
        Separator();
        Console.WriteLine("--- Commands ---");
        Console.WriteLine("ADD USER FirstName LastName Type" +
                          "\n\t(Type: Student | Teacher)");
        Console.WriteLine("ADD EQUIPMENT Type Name Desc (Camera(Megapixels Resolution) | " +
                          "Laptop(CPU RAM) | Projector(Power ConnectionType))" +
                          "\n\t(Type: Camera | Laptop | Projector)" +
                          "\n\t(Resolution: Hd | FullHd)" +
                          "\n\t(ConnectionType: UsbA | UsbC | Hdmi)");
        Console.WriteLine("LIST EQUIPMENT");
        Console.WriteLine("LIST AVAILABLE");
        Console.WriteLine("RENT (UserId | FirstName LastName) EquipId DueDate");
        Console.WriteLine("RETURN (UserId | FirstName LastName) EquipId ReturnDate");
        Console.WriteLine("UNAVAILABLE EquipId");
        Console.WriteLine("LIST RENTALS (UserId | FirstName LastName)");
        Console.WriteLine("LIST OVERDUE");
        Console.WriteLine("SUMMARY");
        Console.WriteLine("HELP");
        Console.WriteLine("EXIT");
        Separator();
    }

    public static void Separator()
    {
        Console.WriteLine("==============================");
    }

    public static void PrintEquipment(Equipment equipment)
    {
        String s = "";
        s += equipment.Id + "\t|\t" + equipment.Name + "\t|\t" + equipment.Description + "\t|\t" + equipment.Status;
        Console.WriteLine(s);
    }
}