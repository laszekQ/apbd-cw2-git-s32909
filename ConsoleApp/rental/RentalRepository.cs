using ConsoleApp.equipment;
using ConsoleApp.users;

namespace ConsoleApp.rental;

public class RentalRepository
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
    }
}