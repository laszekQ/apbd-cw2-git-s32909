using ConsoleApp.equipment;
using ConsoleApp.equipment.enums;
using ConsoleApp.users;

namespace ConsoleApp.rental;

public class Rental
{
    public User RentalUser { get; private set; }
    public Equipment Equipment { get; private set; }
    
    public DateOnly RentalDate { get; private set; }
    public DateOnly ReturnDate { get; private set; }
    public DateOnly DueDate { get; private set; }
    
    public bool Returned { get; private set; } = false;
    public bool ReturnedOnTime { get; private set; }
    public double LatePenalty { get; private set; }
    public bool PenaltyPaid { get; private set; }
    
    public Rental(User user, Equipment eq, DateOnly rentalDate, DateOnly dueDate)
    {
        RentalUser = user;
        Equipment = eq;
        RentalDate = rentalDate;
        DueDate = dueDate;
        ReturnedOnTime = true;
        PenaltyPaid = false;
    }

    public bool ReturnItem(DateOnly returnDate)
    {
        ReturnDate = returnDate;
        Returned = true;
        Equipment.SetStatus(EStatus.Available);
        if (ReturnDate > DueDate)
        {
            ReturnedOnTime = false;
            LatePenalty = RentalPolicies.CalculatePenalty(returnDate, DueDate);
            return false;
        }
        return true;
    }

    public void PayPenalty()
    {
        PenaltyPaid = true;
    }
}