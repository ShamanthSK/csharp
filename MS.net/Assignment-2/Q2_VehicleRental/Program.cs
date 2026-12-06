namespace Q2_VehicleRental;

class Program
{
    static void Main(string[] args)
    {
        // Created using parameterized constructor
        var car1 = new Car("MH-12-AB-1234", "Toyota Corolla", 60m, 5, true);

        // Created using parameterless constructor + object initializer
        var car2 = new Car
        {
            RegistrationNumber = "MH-14-CD-5678",
            Brand = "Honda Civic",
            DailyRate = 70m,
            SeatingCapacity = 5,
            HasAirConditioning = false
        };

        var bike1 = new Motorbike
        {
            RegistrationNumber = "MH-12-XY-9999",
            Brand = "Yamaha R15",
            DailyRate = 30m,
            EngineCc = 155
        };

        List<Vehicle> fleet = new() { car1, car2, bike1 };

        Console.WriteLine("=== Vehicle Fleet (Method Overriding & Abstract Methods) ===");
        foreach (Vehicle v in fleet)
        {
            v.DisplayDetails();
            Console.WriteLine($"  5-Day Rental Cost: {v.CalculateRentalCost(5):C}");
        }

        Console.WriteLine("\n=== Method Hiding Demonstration ===");
        Vehicle baseRef = car1;
        Console.Write("Base reference (Vehicle): ");
        baseRef.ShowRentalPolicy(); // Calls Vehicle.ShowRentalPolicy()

        Console.Write("Derived reference (Car):  ");
        car1.ShowRentalPolicy();    // Calls Car.ShowRentalPolicy()

        Console.Write("Derived reference (Bike): ");
        bike1.ShowRentalPolicy();   // Calls Motorbike.ShowRentalPolicy()
    }
}
