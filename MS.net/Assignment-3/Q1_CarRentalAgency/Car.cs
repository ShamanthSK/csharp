namespace Q1_CarRentalAgency;

public class Car
{
    public string Make { get; set; }
    public string Model { get; set; }
    public decimal RentalPrice { get; set; }
    public bool IsAvailable { get; set; }

    public Car(string make, string model, decimal rentalPrice, bool isAvailable = true)
    {
        Make = make;
        Model = model;
        RentalPrice = rentalPrice;
        IsAvailable = isAvailable;
    }

    public override string ToString()
    {
        string status = IsAvailable ? "Available" : "Rented";
        return $"{Make} {Model} | Price: {RentalPrice:C}/day | Status: {status}";
    }
}
