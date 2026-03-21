using ConsoleApp.equipment;
using ConsoleApp.rental;
using ConsoleApp.users;

namespace ConsoleApp;

public class RentalController 
{
    private IRentalRepo RentalRepository { get; set; }
    private IEquipmentRepo EquipmentRepository { get; set; }
    private IUserRepo UserRepository { get; set; }

    public RentalController(IRentalRepo rentalRepo, IEquipmentRepo equipmentRepo, IUserRepo userRepo)
    {
        RentalRepository = rentalRepo;
        EquipmentRepository = equipmentRepo;
        UserRepository = userRepo;
    }
}