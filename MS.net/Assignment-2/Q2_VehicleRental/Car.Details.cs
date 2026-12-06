namespace Q2_VehicleRental;

public partial class Car : Vehicle
{
    public int SeatingCapacity { get; set; }
    public bool HasAirConditioning { get; set; }

    public Car() : base()
    {
    }

    public Car(string registrationNumber, string brand, decimal dailyRate, int seatingCapacity, bool hasAirConditioning)
        : base(registrationNumber, brand, dailyRate)
    {
        SeatingCapacity = seatingCapacity;
        HasAirConditioning = hasAirConditioning;
    }
}
