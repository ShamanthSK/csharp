namespace Q2_VehicleRental;

public class Motorbike : Vehicle
{
    public int EngineCc { get; set; }

    public Motorbike() : base()
    {
    }

    public Motorbike(string registrationNumber, string brand, decimal dailyRate, int engineCc)
        : base(registrationNumber, brand, dailyRate)
    {
        EngineCc = engineCc;
    }

    public override decimal CalculateRentalCost(int days)
    {
        // 10% discount for rentals of 5 or more days
        decimal total = DailyRate * days;
        return days >= 5 ? total * 0.90m : total;
    }

    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine($"  Engine: {EngineCc} cc");
    }

    public new void ShowRentalPolicy()
    {
        Console.WriteLine("Motorbike Rental Policy: Helmet mandatory for rider and pillion.");
    }
}
