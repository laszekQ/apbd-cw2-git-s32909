using ConsoleApp.equipment;
using ConsoleApp.users;

namespace ConsoleApp.rental;

public static class RentalPolicies
{
    public static double PenaltyPerDay { get; private set; } = 0.75;
    public static int MaximumRentalsStudent { get; private set; } = 2;
    public static int MaximumRentalsEmployee { get; private set; } = 5;

    public static void ChangePenalty(double penalty)
    {
        PenaltyPerDay = penalty;        
    }

    public static void ChangePenaltyByValue(double value)
    {
        PenaltyPerDay += value;
    }

    public static void ChangePenaltyByPercentage(double percentage)
    {
        PenaltyPerDay *= percentage;
    }

    public static double CalculatePenalty(DateOnly returnDate, DateOnly dueDate)
    {
        double daysLate = dueDate.Year *  365 + dueDate.Month * 30 + dueDate.Day;
        daysLate -= returnDate.Year * 365 + returnDate.Month * 30 + returnDate.Day;
        return daysLate *  PenaltyPerDay;
    }
}