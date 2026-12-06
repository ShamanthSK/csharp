namespace Q1_CarRentalAgency;

class Program
{
    static void Main(string[] args)
    {
        var agency = new CarRentalAgency("CityDrive Rentals");
        agency.AddCar(new Car("Toyota", "Camry", 55m));
        agency.AddCar(new Car("Honda", "City", 45m));
        agency.AddCar(new Car("Hyundai", "Creta", 65m));

        agency.DisplayAllCars();

        Console.WriteLine();
        agency.RentCar("Toyota", "Camry", 3);
        agency.RentCar("Toyota", "Camry", 2); // Already rented

        agency.DisplayAvailableCars();

        Console.WriteLine();
        agency.ReturnCar("Toyota", "Camry");
        agency.DisplayAllCars();
    }
}
