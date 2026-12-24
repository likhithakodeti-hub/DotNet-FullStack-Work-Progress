namespace VehicleRentalSystem.Models;

public class Car : Vehicle
{
    public int NumberOfSeats { get; set; }
    public string FuelType { get; set; }
    public bool IsACAvailable { get; set; }

    public Car(int id, string name, decimal price, string registration, int seats, string fuel, bool ac)
        : base(id, name, price)
    {
        RegistrationNumber = registration;
        NumberOfSeats = seats;
        FuelType = fuel;
        IsACAvailable = ac;
    }

    public void ShowCarFeatures() => Console.WriteLine($"{VehicleName}: AC {(IsACAvailable ? "on" : "not fitted")}, {FuelType} engine");

    public override decimal CalculateRental(int days) => base.CalculateRental(days) + 500m;

    public override void DisplayVehicleDetails()
    {
        base.DisplayVehicleDetails();
        Console.WriteLine($"Number of Seats     : {NumberOfSeats}\nFuel Type           : {FuelType}\nAC Available        : {(IsACAvailable ? "Yes" : "No")}");
        DisplayAvailability();
    }
}
