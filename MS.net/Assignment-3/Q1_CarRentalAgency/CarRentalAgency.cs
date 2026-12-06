namespace Q1_CarRentalAgency;

public class CarRentalAgency
{
    public string Name { get; }
    private readonly List<Car> _cars = new();

    public CarRentalAgency(string name)
    {
        Name = name;
    }

    public void AddCar(Car car) => _cars.Add(car);

    public void DisplayAllCars()
    {
        Console.WriteLine($"\n--- {Name} Fleet ---");
        foreach (Car car in _cars)
        {
            Console.WriteLine(car);
        }
    }

    public void DisplayAvailableCars()
    {
        Console.WriteLine($"\n--- Available Cars at {Name} ---");
        foreach (Car car in _cars.Where(c => c.IsAvailable))
        {
            Console.WriteLine(car);
        }
    }

    public bool RentCar(string make, string model, int days)
    {
        Car? car = _cars.FirstOrDefault(c =>
            c.Make.Equals(make, StringComparison.OrdinalIgnoreCase) &&
            c.Model.Equals(model, StringComparison.OrdinalIgnoreCase) &&
            c.IsAvailable);

        if (car is null)
        {
            Console.WriteLine($"Sorry, {make} {model} is not available for rent.");
            return false;
        }

        car.IsAvailable = false;
        decimal total = car.RentalPrice * days;
        Console.WriteLine($"Rented {car.Make} {car.Model} for {days} days. Total cost: {total:C}");
        return true;
    }

    public bool ReturnCar(string make, string model)
    {
        Car? car = _cars.FirstOrDefault(c =>
            c.Make.Equals(make, StringComparison.OrdinalIgnoreCase) &&
            c.Model.Equals(model, StringComparison.OrdinalIgnoreCase) &&
            !c.IsAvailable);

        if (car is null)
        {
            Console.WriteLine($"No rented {make} {model} found.");
            return false;
        }

        car.IsAvailable = true;
        Console.WriteLine($"Returned {car.Make} {car.Model}. Thank you!");
        return true;
    }
}
