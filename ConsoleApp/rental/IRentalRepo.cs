using ConsoleApp.equipment;
using ConsoleApp.users;

namespace ConsoleApp.rental;

public interface IRentalRepo
{
    public Dictionary<User, LinkedList<Rental>>.ValueCollection GetRentals();
    public LinkedList<Rental> GetRentals(User user);
    public void Rent(User user, Equipment equipment, DateOnly dueDate);
    public bool Return(User user, Equipment equipment, DateOnly returnDate);
}