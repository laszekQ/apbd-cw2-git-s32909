using ConsoleApp.equipment;
using ConsoleApp.equipment.enums;
using ConsoleApp.rental;
using ConsoleApp.users;
using ConsoleApp.users.enums;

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

    public void Rent(String userId, String equipmentId, String dueDate)
    {
        User? u = UserRepository.GetUser(Convert.ToInt32(userId));
        if (u == null)
        {
            Console.Error.WriteLine($"User {userId} not found");
            return;
        }
        Equipment? e = EquipmentRepository.GetEquipment(Convert.ToInt32(equipmentId));
        if (e == null)
        {
            Console.Error.WriteLine($"Equipment {equipmentId} not found");
            return;
        }

        DateOnly d;
        try
        {
            d = DateOnly.Parse(dueDate);
        }
        catch (FormatException)
        {
            Console.Error.WriteLine("Invalid due date");
            return;
        }

        if (e.Status == EStatus.Unavailable || e.Status == EStatus.Taken)
        {
            Console.WriteLine($"Equipment cannot be rented");
            return;
        }

        int rentCount = 0;
        LinkedList<Rental> rentals = RentalRepository.GetRentals(u);
        foreach (Rental r in rentals)
            if (!r.Returned)
                rentCount++;
        if (u.UserType == EUserTypes.Student && rentCount >= 2)
        {
            Console.WriteLine($"{u.FirstName} {u.LastName} is a student and can't rent more than 2 items!");
            return;
        }

        if (u.UserType == EUserTypes.Teacher && rentCount >= 5)
        {
            Console.WriteLine($"{u.FirstName} {u.LastName} is a teacher and can't rent more than 5 items!");
            return;
        }

        RentalRepository.Rent(u, e, d);
    }

    public void Return(String userId, String equipmentId, String returnDate)
    {
        User? u = UserRepository.GetUser(Convert.ToInt32(userId));
        if (u == null)
        {
            Console.Error.WriteLine($"User {userId} not found");
            return;
        }
        Equipment? e = EquipmentRepository.GetEquipment(Convert.ToInt32(equipmentId));
        if (e == null)
        {
            Console.Error.WriteLine($"Equipment {equipmentId} not found");
            return;
        }

        DateOnly d;
        try
        {
            d = DateOnly.Parse(returnDate);
        }
        catch (FormatException)
        {
            Console.Error.WriteLine("Invalid due date");
            return;
        }

        if (RentalRepository.Return(u, e, d))
        {
            Console.WriteLine($"{u.FirstName} {u.LastName} successfully returned {e.Name}");
        }
    }

    public LinkedList<Rental>? GetRentals(String uId)
    {
        int userId = Convert.ToInt32(uId);
        User? u = UserRepository.GetUser(userId);
        if (u == null)
        {
            Console.Error.WriteLine($"User {userId} not found");
            return null;
        }
        
        LinkedList<Rental> rentals = RentalRepository.GetRentals(u);
        LinkedList<Rental> active = new LinkedList<Rental>();
        foreach (Rental r in rentals)
            if (!r.Returned)
                active.AddLast(r);
        return active;
    }
    
    public LinkedList<Rental>? GetRentals(String firstName, String lastName)
    {
        User? u = UserRepository.GetUser(firstName, lastName);
        if (u == null)
        {
            Console.Error.WriteLine($"User {firstName} {lastName} not found");
            return null;
        }
        
        LinkedList<Rental> rentals = RentalRepository.GetRentals(u);
        LinkedList<Rental> active = new LinkedList<Rental>();
        foreach (Rental r in rentals)
            if (!r.Returned)
                active.AddLast(r);
        return active;
    }

    public LinkedList<Rental> GetOverdueRentals()
    {
        var rentals = RentalRepository.GetRentals();
        LinkedList<Rental> overdue = new LinkedList<Rental>();
        foreach (LinkedList<Rental> lr in rentals)
            foreach (Rental r in lr)
                if (!r.Returned && r.DueDate < DateOnly.FromDateTime(DateTime.Now))
                    overdue.AddLast(r);
        return overdue;
    }

    public String GenerateSummary()
    {
        String s = "";
        s += $"Total users count: {UserRepository.GetUsers().Count}\n";
        var users = UserRepository.GetUsers();
        int teach = 0, stud = 0;
        foreach (User user in users)
            if(user.UserType == EUserTypes.Teacher)
                teach++;
            else if(user.UserType == EUserTypes.Student)
                stud++;
        s += $"\tAmongThem:\n\t\tTeachers: {teach}\n\t\tStudents: {stud}\n";
        
        var rentals = RentalRepository.GetRentals();
        LinkedList<Rental> active = new LinkedList<Rental>();
        foreach (LinkedList<Rental> lr in rentals)
            foreach (Rental r in lr)
                if (!r.Returned)
                    active.AddLast(r);
        LinkedList<Rental> overdue = GetOverdueRentals();

        s += $"Total rentals count: {rentals.Count()}\nActive: {active.Count}\n\tAmong them overdue: {overdue.Count}";
        return s;
    }
}