namespace Q2_VehicleRental;

public partial class Car
{
    // Method overriding of abstract method
    public override decimal CalculateRentalCost(int days)
    {
        decimal acSurcharge = HasAirConditioning ? 15m * days : 0m;
        return (DailyRate * days) + acSurcharge;
    }

    // Method overriding of virtual method
    public override void DisplayDetails()
    {
        base.DisplayDetails();
        Console.WriteLine($"  Seats: {SeatingCapacity}, AC: {HasAirConditioning}");
    }

    // Method hiding using 'new'
    public new void ShowRentalPolicy()
    {
        Console.WriteLine("Car Rental Policy: Full tank return required; AC surcharge applies.");
    }
}
