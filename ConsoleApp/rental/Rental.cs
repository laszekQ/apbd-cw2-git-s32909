using ConsoleApp.equipment;
using ConsoleApp.users;

namespace ConsoleApp.rental;

public class Rental
{
    public User RentalUser { get; private set; }
    public Equipment Equipment { get; private set; }
    
    public DateOnly RentalDate { get; private set; }
    public DateOnly ReturnDate { get; private set; }
    public DateOnly DueDate { get; private set; }
    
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
        if (ReturnDate > DueDate)
        {
            ReturnedOnTime = false;
            
            double daysLate = DueDate.Year *  365 + DueDate.Month * 30 + DueDate.Day;
                    daysLate -= ReturnDate.Year * 365 + ReturnDate.Month * 30 + ReturnDate.Day;
            LatePenalty = RentalPolicies.PenaltyPerDay * daysLate;
            return false;
        }
        return true;
    }

    public void PayPenalty()
    {
        PenaltyPaid = true;
    }
}