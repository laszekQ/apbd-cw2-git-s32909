namespace ConsoleApp.rental;

public static class RentalPolicies
{
    public static double PenaltyPerDay { get; private set; } = 0.75;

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
}