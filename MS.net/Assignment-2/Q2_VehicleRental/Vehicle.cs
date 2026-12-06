namespace Q2_VehicleRental;

public abstract class Vehicle
{
    public string RegistrationNumber { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal DailyRate { get; set; }

    protected Vehicle()
    {
    }

    protected Vehicle(string registrationNumber, string brand, decimal dailyRate)
    {
        RegistrationNumber = registrationNumber;
        Brand = brand;
        DailyRate = dailyRate;
    }

    // Abstract method: must be implemented by derived classes
    public abstract decimal CalculateRentalCost(int days);

    // Virtual method: can be overridden by derived classes
    public virtual void DisplayDetails()
    {
        Console.WriteLine($"[{GetType().Name}] {Brand} ({RegistrationNumber}) - Rate: {DailyRate:C}/day");
    }

    // Non-virtual method: used to demonstrate method hiding ('new') in derived classes
    public void ShowRentalPolicy()
    {
        Console.WriteLine("Standard Vehicle Policy: Valid driver's license and security deposit required.");
    }
}
