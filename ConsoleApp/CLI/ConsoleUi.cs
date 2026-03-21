using ConsoleApp.equipment;
using ConsoleApp.rental;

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
        Console.WriteLine("==========================================================================================");
    }

    public static void PrintEquipment(Equipment equipment)
    {
        String s = "";
        s += equipment.Id.ToString().PadLeft(5) + " | " + equipment.Name.PadLeft(15) + " | " + equipment.Description.PadLeft(30) + 
             " | " + equipment.Status.ToString().PadRight(10);
        Console.WriteLine(s);
    }

    public static void PrintRental(Rental rental)
    {
        String s = "";
        s += rental.RentalUser.FirstName.PadLeft(15) + " | " + rental.RentalUser.LastName.PadLeft(15) + " | " +
             rental.Equipment.Name.PadLeft(15) + " | " + rental.Equipment.Id.ToString().PadLeft(5) + " | " +
             rental.RentalDate.ToString().PadLeft(10) + " | " + rental.DueDate.ToString().PadRight(10);
        Console.WriteLine(s);
    }
}