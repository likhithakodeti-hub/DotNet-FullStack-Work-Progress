
namespace VehicleRentalSystem.Models;

public class Vehicle
{
    // Instance fields
    private int vehicleId;
    // vehicleName is the backing field of the auto-implemented VehicleName property
    private decimal rentalPricePerDay = 100m;
    private string registrationNumber = "NOT-SET";
    private bool isAvailable;

    // Static, constant and readonly fields
    public static string companyName;
    public static int totalVehicles;
    public static int totalBookings;
    public static decimal totalRevenue;

    private static int nextGeneratedId = 1000;

    public const decimal GST_RATE = 18m;
    public const int MAX_RENTAL_DAYS = 30;

    public readonly DateTime registrationDate;

    // Static constructor
    static Vehicle()
    {
        companyName = "ABC Vehicle Rentals";
        totalVehicles = 0;
        totalBookings = 0;
        totalRevenue = 0m;

        Console.WriteLine("Vehicle class initialized. Static constructor executed once.");
    }

    // Parameterless constructor
    public Vehicle() : this(0, "Default Vehicle", 100m)
    {
        Console.WriteLine("Vehicle parameterless constructor executed.");
    }

    // Two-parameter constructor
    public Vehicle(int vehicleId, string vehicleName)
        : this(vehicleId, vehicleName, 100m)
    {
        Console.WriteLine("Vehicle two-parameter constructor executed.");
    }

    // Three-parameter constructor
    public Vehicle(int vehicleId, string vehicleName, decimal rentalPricePerDay)
    {
        this.vehicleId = vehicleId;
        this.VehicleName = vehicleName;
        this.RentalPricePerDay = rentalPricePerDay;

        this.isAvailable = true;
        this.registrationDate = DateTime.Now;

        this.RegistrationNumber = "REG-" + vehicleId;

        totalVehicles++;

        Console.WriteLine("Vehicle three-parameter constructor executed.");
    }

    // Copy constructor
    public Vehicle(Vehicle existingVehicle)
        : this(
            nextGeneratedId++,
            existingVehicle.VehicleName + " Copy",
            existingVehicle.RentalPricePerDay)
    {
        VehicleColor = existingVehicle.VehicleColor;
        RegistrationNumber = "COPY-" + VehicleId;

        Console.WriteLine("Vehicle copy constructor executed.");
    }

    // Properties
    public int VehicleId => vehicleId;

    public string VehicleName { get; set; }

    public string VehicleColor { get; set; } = "White";

    public string RegistrationNumber
    {
        get => registrationNumber;
        init => registrationNumber = value;
    }

    public decimal RentalPricePerDay
    {
        get => rentalPricePerDay;
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Invalid rental price. It must be greater than zero.");
                return;
            }

            rentalPricePerDay = value;
        }
    }

    public bool IsAvailable
    {
        get => isAvailable;
        protected set => isAvailable = value;
    }

    public int RentalDays { get; set; } = 1;

    public decimal TotalRentalAmount =>
        RentalPricePerDay * RentalDays;

    public decimal GSTAmount =>
        TotalRentalAmount * GST_RATE / 100m;

    // Virtual method
    public virtual decimal CalculateRental(int days)
    {
        return RentalPricePerDay * days;
    }

    // Display vehicle details
    public virtual void DisplayVehicleDetails()
    {
        Console.WriteLine($"\n{new string('=', 40)}\n             VEHICLE DETAILS\n{new string('=', 40)}");
        Console.WriteLine($"Vehicle ID          : {VehicleId}");
        Console.WriteLine($"Vehicle Name        : {VehicleName}");
        Console.WriteLine($"Vehicle Type        : {GetType().Name}");
        Console.WriteLine($"Registration Number : {RegistrationNumber}");
        Console.WriteLine($"Rental Price/Day    : Rs. {RentalPricePerDay}");
        Console.WriteLine($"Vehicle Color       : {VehicleColor}");
        Console.WriteLine($"Registration Date   : {registrationDate:dd-MM-yyyy}");

        // Subclasses print this after their own fields
        if (GetType() == typeof(Vehicle))
            DisplayAvailability();
    }

    protected void DisplayAvailability()
    {
        Console.WriteLine($"Availability        : {(IsAvailable ? "Available" : "Rented")}");
    }

    // Rent vehicle
    public void RentVehicle()
    {
        if (!IsAvailable)
        {
            Console.WriteLine("Vehicle is already rented.");
        }
        else
        {
            IsAvailable = false;
            Console.WriteLine("Vehicle marked as rented.");
        }
    }

    // Return vehicle
    public void ReturnVehicle()
    {
        if (IsAvailable)
        {
            Console.WriteLine("Vehicle is already available.");
            return;
        }

        IsAvailable = true;
        Console.WriteLine("Vehicle returned successfully.");
    }

    public decimal CalculateRentalAmount(int days)
    {
        return CalculateRental(days);
    }

    public void UpdateRentalPrice(decimal price)
    {
        RentalPricePerDay = price;
    }

    // Demonstrates this keyword
    public void DisplayUsingThis()
    {
        this.DisplayVehicleDetails();
    }

    // Static methods
    public static void DisplayCompanyDetails()
    {
        Console.WriteLine($"Company: {companyName}");
        Console.WriteLine($"GST Rate: {GST_RATE}%");
        Console.WriteLine($"Maximum Rental Days: {MAX_RENTAL_DAYS}");
    }

    public static void DisplayStatistics()
    {
        Console.WriteLine($"Total Vehicles : {totalVehicles}");
        Console.WriteLine($"Total Bookings : {totalBookings}");
        Console.WriteLine($"Total Revenue  : Rs. {totalRevenue:F2}");
    }

    public static decimal CalculateGST(decimal amount)
    {
        return amount * GST_RATE / 100m;
    }

    public static bool ValidateRentalDays(int days)
    {
        return days >= 1 && days <= MAX_RENTAL_DAYS;
    }

    public static int GenerateVehicleId()
    {
        return nextGeneratedId++;
    }
}
