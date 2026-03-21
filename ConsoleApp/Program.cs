using ConsoleApp;
using ConsoleApp.CLI;
using ConsoleApp.equipment;
using ConsoleApp.equipment.enums;
using ConsoleApp.rental;
using ConsoleApp.users;
using ConsoleApp.users.enums;

UserRepository userRepository = new UserRepository();
EquipmentRepository equipmentRepository = new EquipmentRepository();
RentalRepository rentalRepository = new RentalRepository();

DataController dataController = new DataController(userRepository, equipmentRepository);
RentalController rentalController = new RentalController(rentalRepository, equipmentRepository, userRepository);

// DUMMY DATA
userRepository.AddUser("Alex", "Undersky", EUserTypes.Student);
userRepository.AddUser("Mateusz", "Gogloza", EUserTypes.Student);
userRepository.AddUser("Jan", "Kowalski", EUserTypes.Teacher);
userRepository.AddUser("Andrzej", "Kminic", EUserTypes.Teacher);

equipmentRepository.AddEquipment(new Laptop("Asus FX506LI", "Asus", EStatus.Available, "IntelCore i10", 16));
equipmentRepository.AddEquipment(new Camera("Canon", "Cannon",  EStatus.Available, 48, EResolution.FullHd));
equipmentRepository.AddEquipment(new Projector("Hitachi", "Hitachi Magic Projector", EStatus.Available, 80, EConnectionType.Hdmi));
equipmentRepository.AddEquipment(new Camera("Canon", "Cannon",  EStatus.Available, 48, EResolution.FullHd));
equipmentRepository.AddEquipment(new Projector("Hitachi", "Hitachi Magic Projector", EStatus.Available, 80, EConnectionType.Hdmi));
equipmentRepository.AddEquipment(new Camera("Canon", "Cannon",  EStatus.Available, 48, EResolution.FullHd));
equipmentRepository.AddEquipment(new Projector("Hitachi", "Hitachi Magic Projector", EStatus.Unavailable, 80, EConnectionType.Hdmi));

// DEMONSTRATION
// RENTAL
rentalController.Rent("0", "0", "2026-09-15");
Console.Write("\n");

// INVALID RENTAL (EXCEEDING LIMIT)
rentalController.Rent("0", "1", "2026-09-15");
rentalController.Rent("0", "2", "2026-09-15");
Console.Write("\n");

// RETURN ON TIME
rentalController.Return("0", "0", "2026-09-14");
Console.Write("\n");

// DELAYED RETURN
rentalController.Return("0", "1", "2026-09-25");
Console.Write("\n");

// REPORT
Console.WriteLine(rentalController.GenerateSummary());

ConsoleUi.PrintCommands();

String[] com;
do
{
    com = InputHandler.GetCommand();

    switch (com[0])
    {
        case "ADD":
            ConsoleUi.Separator();
            switch (com[1])
            {
                case "USER":
                    dataController.AddUser(com[2], com[3], com[4]);
                    break;
                case "EQUIPMENT":
                    dataController.AddEquipment(com[2], com[3], com[4], com[5], com[6]);
                    break;
            }
            ConsoleUi.Separator();
            break;
        
        case "LIST":
            ConsoleUi.Separator();
            switch (com[1])
            {
                case "EQUIPMENT":
                    LinkedList<Equipment> list = dataController.GetEquipment();
                    foreach (Equipment e in list)
                        ConsoleUi.PrintEquipment(e);
                    break;
                
                case "AVAILABLE":
                    LinkedList<Equipment> availableList = dataController.GetAvailableEq();
                    foreach (Equipment e in availableList)
                        ConsoleUi.PrintEquipment(e);
                    break;
                
                case "RENTALS":
                    LinkedList<Rental>? rentals;
                    try
                    {
                        int uId = int.Parse(com[2]);
                        rentals = rentalController.GetRentals(com[2]);
                    }
                    catch (FormatException)
                    {
                        rentals = rentalController.GetRentals(com[2], com[3]);
                    }
                    
                    if (rentals == null)
                        break;
                    
                    foreach (Rental e in rentals)
                        ConsoleUi.PrintRental(e);
                    break;
                    
                case "OVERDUE":
                    var overList = rentalController.GetOverdueRentals();
                    foreach (Rental e in overList)
                        ConsoleUi.PrintRental(e);
                    break;
            }
            ConsoleUi.Separator();
            break;
        
        case "RENT":
            ConsoleUi.Separator();
            try
            {
                int uId = int.Parse(com[1]);
                rentalController.Rent(com[1], com[2], com[3]);
            }
            catch (FormatException)
            {
                rentalController.Rent(dataController.GetUserId(com[1], com[2]).ToString(), com[3], com[4]);
            }
            ConsoleUi.Separator();
            break;
        
        case "RETURN":
            ConsoleUi.Separator();
            try
            {
                int uId = int.Parse(com[1]);
                rentalController.Return(com[1], com[2], com[3]);
            }
            catch (FormatException)
            {
                rentalController.Return(dataController.GetUserId(com[1], com[2]).ToString(), com[3], com[4]);
            }
            ConsoleUi.Separator();
            break;
        
        case "UNAVAILABLE":
            ConsoleUi.Separator();
            dataController.MarkUnAvailable(Convert.ToInt32(com[1]));
            ConsoleUi.Separator();
            break;
        
        case "SUMMARY":
            String str = rentalController.GenerateSummary();
            ConsoleUi.Separator();
            Console.WriteLine(str);
            ConsoleUi.Separator();
            break;
        
        case "HELP":
            ConsoleUi.PrintCommands();
            break;
        
        case "EXIT":
            return;
    }
}
while (com[0] != "EXIT");