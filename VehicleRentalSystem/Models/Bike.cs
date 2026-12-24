namespace VehicleRentalSystem.Models;

public class Bike : Vehicle
{
    public int EngineCapacity { get; set; }
    public bool HelmetAvailable { get; set; }
    public decimal Mileage { get; set; }

    public Bike(int id, string name, decimal price, string registration, int engine, bool helmet, decimal mileage)
        : base(id, name, price)
    {
        RegistrationNumber = registration;
        EngineCapacity = engine;
        HelmetAvailable = helmet;
        Mileage = mileage;
    }

    public void ShowHelmetStatus() => Console.WriteLine($"{VehicleName}: helmet {(HelmetAvailable ? "provided" : "not provided")}");

    public override decimal CalculateRental(int days) => base.CalculateRental(days) + 100m;

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine($"Engine Capacity     : {EngineCapacity} cc\nHelmet Available    : {(HelmetAvailable ? "Yes" : "No")}\nMileage             : {Mileage} km/l");
        DisplayAvailability();
    }
}
