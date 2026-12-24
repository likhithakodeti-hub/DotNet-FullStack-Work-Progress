namespace VehicleRentalSystem.Models;

public class Truck : Vehicle
{
    public decimal LoadingCapacity { get; set; }
    public int NumberOfWheels { get; set; }
    public decimal MaximumLoad { get; set; }

    public Truck(int id, string name, decimal price, string registration, decimal capacity, int wheels, decimal maxLoad)
        : base(id, name, price)
    {
        RegistrationNumber = registration;
        LoadingCapacity = capacity;
        NumberOfWheels = wheels;
        MaximumLoad = maxLoad;
    }

    public void ShowLoadStatus() => Console.WriteLine($"{VehicleName}: can carry up to {MaximumLoad} tons");

    public override decimal CalculateRental(int days) => base.CalculateRental(days) + 1000m;

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine($"Loading Capacity    : {LoadingCapacity} tons\nNumber of Wheels     : {NumberOfWheels}\nMaximum Load         : {MaximumLoad} tons");
        DisplayAvailability();
    }
}
