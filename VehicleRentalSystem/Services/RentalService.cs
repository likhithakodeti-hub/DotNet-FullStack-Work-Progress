
using VehicleRentalSystem.Models;

namespace VehicleRentalSystem.Services;

public class RentalService
{
    private readonly List<Vehicle> vehicles;
    private readonly List<Rental> bookings;

    private readonly List<Customer> customers = new();

    public void AddCustomer(Customer customer) => customers.Add(customer);

    public bool RegistrationExists(string number) => vehicles.Any(
        v => v.RegistrationNumber.Equals(number, StringComparison.OrdinalIgnoreCase));

    public RentalService(List<Vehicle> vehicles, List<Rental> bookings)
    {
        this.vehicles = vehicles;
        this.bookings = bookings;
    }

    // Static method overloading
    public static decimal CalculateBill(decimal price)
    {
        return price;
    }

    public static decimal CalculateBill(decimal price, int days)
    {
        return price * days;
    }

    public static decimal CalculateBill(
        decimal price,
        int days,
        decimal discount)
    {
        if (price <= 0 || days <= 0 || discount < 0 || discount > 100)
            return 0m;

        decimal amount = price * days;

        return amount - amount * discount / 100m;
    }

    // Search method overloading
    public Vehicle? SearchVehicle(int vehicleId)
    {
        return vehicles.FirstOrDefault(v => v.VehicleId == vehicleId);
    }

    public Vehicle? SearchVehicle(string vehicleName)
    {
        if (string.IsNullOrWhiteSpace(vehicleName))
            return null;

        return vehicles.FirstOrDefault(
            v => v.VehicleName.Contains(
                vehicleName,
                StringComparison.OrdinalIgnoreCase));
    }

    public Vehicle? SearchVehicle(decimal maximumRentalPrice)
    {
        return vehicles.FirstOrDefault(
            v => v.RentalPricePerDay <= maximumRentalPrice);
    }

    // DisplayBooking method overloading
    public void DisplayBooking(int bookingId, string customerName)
    {
        Console.WriteLine($"Booking ID: {bookingId}, Customer: {customerName}");
    }

    public void DisplayBooking(string customerName, int bookingId)
    {
        Console.WriteLine($"Customer: {customerName}, Booking ID: {bookingId}");
    }

    // out parameter
    public void CalculateRentalBill(
        decimal price,
        int days,
        out decimal baseAmount,
        out decimal gst,
        out decimal finalAmount)
    {
        baseAmount = price * days;
        gst = Vehicle.CalculateGST(baseAmount);
        finalAmount = baseAmount + gst;
    }

    // in parameter
    public void DisplayRentalPrice(in decimal price)
    {
        // price = 0m;  // Uncommenting gives error CS8331: an 'in' parameter is read-only
        Console.WriteLine($"Rental price per day: Rs. {price}");
    }

    // params parameter
    public decimal CalculateTotalAdditionalCharges(params decimal[] charges)
    {
        return charges.Sum();
    }

    // Optional parameters
    public void BookVehicle(
        int vehicleId,
        string customerName,
        int rentalDays = 1,
        bool insuranceRequired = false,
        decimal discountPercentage = 0m)
    {
        Vehicle? vehicle = SearchVehicle(vehicleId);

        if (vehicle == null)
        {
            Console.WriteLine("Vehicle not found.");
            return;
        }

        if (!vehicle.IsAvailable)
        {
            Console.WriteLine("Vehicle is not available.");
            return;
        }

        if (!Vehicle.ValidateRentalDays(rentalDays))
        {
            Console.WriteLine("Invalid rental days. Enter 1 to 30.");
            return;
        }

        if (discountPercentage < 0 || discountPercentage > 100)
        {
            Console.WriteLine("Invalid discount. Enter a value between 0 and 100.");
            return;
        }

        if (string.IsNullOrWhiteSpace(customerName))
        {
            Console.WriteLine("Customer name is required.");
            return;
        }

        // Use the registered customer, otherwise sample information
        Customer customer = customers.LastOrDefault(
            c => c.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase))
            ?? new Customer(customerName, "sample@email.com", "9876543210");

        decimal baseAmount =
            vehicle.RentalPricePerDay * rentalDays;

        decimal vehicleSpecificCharge =
            vehicle.CalculateRental(rentalDays) - baseAmount;

        decimal insuranceCharge =
            insuranceRequired && vehicle is not Car ? 500m : 0m;

        decimal additional =
            vehicleSpecificCharge + insuranceCharge;

        decimal subtotal = baseAmount + additional;

        decimal discount =
            subtotal * discountPercentage / 100m;

        decimal taxable = subtotal - discount;

        decimal gst = Vehicle.CalculateGST(taxable);

        decimal final = taxable + gst;

        int bookingId = bookings.Count == 0
            ? 1001
            : bookings.Max(b => b.BookingId) + 1;

        vehicle.RentVehicle();

        Rental booking = new Rental(
            bookingId,
            customer,
            vehicle,
            rentalDays,
            additional,
            discountPercentage,
            baseAmount,
            gst,
            final);

        bookings.Add(booking);

        Vehicle.totalBookings++;
        Vehicle.totalRevenue += final;

        string chargeName = vehicle switch
        {
            Car => "Insurance Charge",
            Bike => "Helmet Charge",
            Truck => "Loading Charge",
            _ => "Vehicle Charge"
        };
        string line = new string('-', 40);

        Console.WriteLine($"\n{new string('=', 40)}\n             RENTAL INVOICE\n{new string('=', 40)}");
        Console.WriteLine($"Booking ID          : {bookingId}");
        Console.WriteLine($"Customer Name       : {customer.CustomerName}");
        Console.WriteLine($"Vehicle Name        : {vehicle.VehicleName}");
        Console.WriteLine($"Rental Days         : {rentalDays}\n");
        Console.WriteLine($"Base Rental Amount  : Rs. {baseAmount:0.##}");
        Console.WriteLine($"{chargeName,-20}: Rs. {vehicleSpecificCharge:0.##}");
        if (insuranceCharge > 0)
            Console.WriteLine($"Extra Insurance     : Rs. {insuranceCharge:0.##}");
        Console.WriteLine($"Subtotal            : Rs. {subtotal:0.##}");
        Console.WriteLine($"{$"Discount ({discountPercentage:0.##}%)",-20}: Rs. {discount:0.##}");
        Console.WriteLine($"Taxable Amount      : Rs. {taxable:0.##}");
        Console.WriteLine($"GST (18%)           : Rs. {gst:0.##}");
        Console.WriteLine(line);
        Console.WriteLine($"Final Rental Amount : Rs. {final:0.##}");
        Console.WriteLine(line);
        Console.WriteLine("Vehicle Booked Successfully!");
    }

    // Return vehicle
    public void ReturnVehicle(int bookingId)
    {
        Rental? booking = bookings.FirstOrDefault(
            b => b.BookingId == bookingId && !b.IsReturned);

        if (booking == null)
        {
            Console.WriteLine("Active booking not found.");
            return;
        }

        booking.Vehicle.ReturnVehicle();
        booking.IsReturned = true;
    }

    // Booking history
    public void DisplayBookingHistory()
    {
        if (bookings.Count == 0)
        {
            Console.WriteLine("No bookings yet.");
            return;
        }

        foreach (Rental b in bookings)
        {
            Console.WriteLine(
                $"Booking: {b.BookingId} | Customer: {b.Customer.CustomerName} | Vehicle: {b.Vehicle.VehicleName} | Days: {b.RentalDays} | Amount: Rs. {b.FinalAmount:F2} | {(b.IsReturned ? "Returned" : "Active")}");
        }
    }

    // Display all vehicles
    public void DisplayAllVehicles()
    {
        foreach (Vehicle vehicle in vehicles)
        {
            Console.WriteLine("\n------------------------------");
            vehicle.DisplayVehicleDetails();
        }
    }

    // Display available vehicles
    public void DisplayAvailableVehicles()
    {
        List<Vehicle> available = vehicles
            .Where(v => v.IsAvailable)
            .ToList();

        if (available.Count == 0)
        {
            Console.WriteLine("No vehicles currently available.");
            return;
        }

        foreach (Vehicle vehicle in available)
        {
            vehicle.DisplayVehicleDetails();
        }
    }

    public void AddVehicle(Vehicle vehicle)
    {
        vehicles.Add(vehicle);
    }

    // Demonstrate method overloading
    public void DemonstrateOverloads()
    {
        Console.WriteLine("\nStatic CalculateBill overloads:");

        Console.WriteLine(CalculateBill(1000m));
        Console.WriteLine(CalculateBill(1000m, 3));
        Console.WriteLine(CalculateBill(1000m, 3, 10m));

        Console.WriteLine("Search overloads:");

        Console.WriteLine(SearchVehicle(101)?.VehicleName ?? "Not found");
        Console.WriteLine(SearchVehicle("Creta")?.VehicleName ?? "Not found");
        Console.WriteLine(SearchVehicle(1000m)?.VehicleName ?? "Not found");

        DisplayBooking(1001, "Ravi");
        DisplayBooking("Ravi", 1001);
    }
}
