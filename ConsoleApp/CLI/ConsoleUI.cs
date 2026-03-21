namespace ConsoleApp.CLI;

public class ConsoleUI
{
    private void PrintCommands()
    {
        Console.WriteLine("--- Commands ---");
        Console.WriteLine("ADD USER FirstName LastName Type" +
                          "\n\t(Type: Student | Teacher)");
        Console.WriteLine("ADD EQUIPMENT Type Name Desc Megapixels Resolution" +
                          "\n\t(Type: Camera | Laptop | Projector)" +
                          "\n\t(Resolution: Hd | FullHd)");
        Console.WriteLine("LIST EQUIPMENT");
        Console.WriteLine("LIST AVAILABLE");
        Console.WriteLine("RENT (UserId | FirstName LastName) EquipId DueDate");
        Console.WriteLine("RETURN (UserId | FirstName LastName) EquipId ReturnDate");
        Console.WriteLine("UNAVAILABLE EquipId");
        Console.WriteLine("LIST RENTALS (UserId | FirstName LastName)");
        Console.WriteLine("LIST OVERDUE");
        Console.WriteLine("GENERATE SUMMARY");
        Console.WriteLine("HELP");
    }

    private void Separator()
    {
        Console.WriteLine("==============================");
    }
}