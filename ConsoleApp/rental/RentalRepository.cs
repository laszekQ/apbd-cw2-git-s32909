using ConsoleApp.equipment;
using ConsoleApp.equipment.enums;
using ConsoleApp.users;

namespace ConsoleApp.rental;

public class RentalRepository : IRentalRepo
{
    private Dictionary<User, LinkedList<Rental>> Rentals { get; set; }

    public RentalRepository()
    {
        Rentals = new Dictionary<User, LinkedList<Rental>>();
    }

    public Dictionary<User, LinkedList<Rental>>.ValueCollection GetRentals()
    {
        return Rentals.Values;
    }

    public LinkedList<Rental> GetRentals(User user)
    {
        try
        {
            if (Rentals.TryGetValue(user, out var rentals))
            {
                return rentals;
            }
        }
        catch (ArgumentNullException)
        {
            Console.Error.WriteLine("User is null");
        }

        return new LinkedList<Rental>();
    }

    public void Rent(User user, Equipment equipment, DateOnly dueDate)
    {
        if (!Rentals.TryGetValue(user, out var rentals))
            Rentals.Add(user, new LinkedList<Rental>());
        Rentals[user].AddLast(new Rental(user, equipment,DateOnly.FromDateTime(DateTime.Today) ,dueDate));
        equipment.SetStatus(EStatus.Taken);
    }

    public bool Return(User user, Equipment equipment, DateOnly returnDate)
    {
        Rental? eq = null;
        foreach (var rental in Rentals[user])
            if (rental.Equipment == equipment)
            {
                eq = rental;
            }

        if (eq == null)
        {
            Console.Error.Write($"User {user.FirstName} {user.LastName} hasn't borrowed {equipment.Id}");
            return false;
        }

        if (!eq.ReturnItem(returnDate))
        {
            Console.WriteLine($"Attention! User has to pay the late penalty: {eq.LatePenalty}");
        }

        return true;
    }
}