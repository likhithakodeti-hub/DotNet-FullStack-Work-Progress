using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<Vehicle> vehicles = CreateFleet();

        List<Rental> bookings = new();
        RentalService service = new(vehicles, bookings);


        // The demo uses its own vehicles and bookings, then statistics are restored
        int savedVehicles = Vehicle.totalVehicles;
        int savedBookings = Vehicle.totalBookings;
        decimal savedRevenue = Vehicle.totalRevenue;

        List<Vehicle> demoVehicles = CreateFleet();
        DemonstrateConcepts(new RentalService(demoVehicles, new List<Rental>()), demoVehicles);

        Vehicle.totalVehicles = savedVehicles;
        Vehicle.totalBookings = savedBookings;
        Vehicle.totalRevenue = savedRevenue;
        Console.WriteLine("\nDemonstration complete. Starting the menu.\n");
    

        Vehicle.DisplayCompanyDetails();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========================================\n       VEHICLE RENTAL MANAGEMENT\n========================================");
            Console.WriteLine("\n1. Add Vehicle\n2. Display All Vehicles\n3. Display Available Vehicles\n4. Register Customer\n5. Search Vehicle\n6. Book Vehicle\n7. Return Vehicle\n8. Calculate Rental Bill\n9. Display Booking History\n10. Display Company Statistics\n11. Exit");

            int choice = ReadInt("Enter your choice: ");

            switch (choice)
            {
                case 1:
                    AddVehicle(service);
                    break;

                case 2:
                    service.DisplayAllVehicles();
                    break;

                case 3:
                    service.DisplayAvailableVehicles();
                    break;

                case 4:
                    RegisterCustomer(service);
                    break;

                case 5:
                    SearchVehicle(service);
                    break;

                case 6:
                    BookVehicle(service);
                    break;

                case 7:
                    service.ReturnVehicle(ReadInt("Enter booking ID: "));
                    break;

                case 8:
                    CalculateBillDemo(service);
                    break;

                case 9:
                    service.DisplayBookingHistory();
                    break;

                case 10:
                    Vehicle.DisplayStatistics();
                    break;

                case 11:
                    running = false;
                    Console.WriteLine("Thank you for using ABC Vehicle Rentals.");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }

    // At least two vehicles of each type
    static List<Vehicle> CreateFleet()
    {
        return new List<Vehicle>
        {
            new Car(101, "Hyundai Creta", 1500m, "AP39AB1234", 5, "Petrol", true),
            new Car(102, "Tata Nexon", 1300m, "AP39CD5678", 5, "Diesel", true),
            new Bike(201, "Royal Enfield Classic", 500m, "AP39EF1111", 350, true, 35m),
            new Bike(202, "Honda Activa", 300m, "AP39GH2222", 110, true, 45m),
            new Truck(301, "Tata Lorry", 3000m, "AP39IJ3333", 10m, 10, 12m),
            new Truck(302, "Ashok Leyland", 3500m, "AP39KL4444", 15m, 12, 18m)
        };
    }

    static string ReadLine()
    {
        string? input = Console.ReadLine();
        if (input == null)
        {
            Console.WriteLine("\nInput closed. Exiting.");
            Environment.Exit(0);
        }
        return input.Trim();
    }

    static string ReadRequired(string message)
    {
        while (true)
        {
            string text = ReadText(message);
            if (text.Any(char.IsLetter))
                return text;
            Console.WriteLine("This value is required and must contain letters.");
        }
    }

    static int ReadPositiveInt(string message)
    {
        while (true)
        {
            int value = ReadInt(message);
            if (value > 0)
                return value;
            Console.WriteLine("Value must be greater than zero.");
        }
    }

    // Shows * instead of the PIN digits
    static string ReadPin(string message)
    {
        Console.Write(message);
        if (Console.IsInputRedirected)
            return ReadLine();

        string pin = "";
        ConsoleKeyInfo key;
        while ((key = Console.ReadKey(true)).Key != ConsoleKey.Enter)
        {
            if (key.Key == ConsoleKey.Backspace && pin.Length > 0)
            {
                pin = pin[..^1];
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                pin += key.KeyChar;
                Console.Write('*');
            }
        }
        Console.WriteLine();
        return pin;
    }

    // Read integer with validation
    static int ReadInt(string message)
    {
        int value;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(ReadLine(), out value))
                return value;

            Console.WriteLine("Please enter a valid whole number.");
        }
    }

    // Read decimal with validation
    static decimal ReadDecimal(string message)
    {
        decimal value;

        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(ReadLine(), out value))
                return value;

            Console.WriteLine("Please enter a valid amount.");
        }
    }

    // Read positive rental price
    static decimal ReadPositiveDecimal(string message)
    {
        decimal value;

        while (true)
        {
            value = ReadDecimal(message);

            if (value > 0)
                return value;

            Console.WriteLine("Rental price must be greater than zero.");
        }
    }

    // Read discount percentage between 0 and 100
    static decimal ReadDiscount()
    {
        decimal discount;

        while (true)
        {
            discount = ReadDecimal("Discount percentage (0 if none): ");

            if (discount >= 0 && discount <= 100)
                return discount;

            Console.WriteLine("Discount must be between 0 and 100.");
        }
    }

    // Accept yes/y and no/n
    static bool ReadYesNo(string message)
    {
        while (true)
        {
            string answer = ReadText(message);

            if (answer.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
                answer.Equals("y", StringComparison.OrdinalIgnoreCase))
                return true;

            if (answer.Equals("no", StringComparison.OrdinalIgnoreCase) ||
                answer.Equals("n", StringComparison.OrdinalIgnoreCase))
                return false;

            Console.WriteLine("Please enter yes/y or no/n.");
        }
    }

    // Read text
    static string ReadText(string message)
    {
        Console.Write(message);
        return ReadLine();
    }

    // Add vehicle
    static void AddVehicle(RentalService service)
    {
        Console.WriteLine("1. Car  2. Bike  3. Truck");

        int type = ReadInt("Choose vehicle type: ");

        if (type < 1 || type > 3)
        {
            Console.WriteLine("Invalid vehicle type.");
            return;
        }

        int id = Vehicle.GenerateVehicleId();

        string name;

while (true)
{
    Console.Write("Vehicle name: ");
    name = ReadLine();

    if (name.Length >= 2 && name.Any(char.IsLetter))
        break;

    Console.WriteLine("Invalid vehicle name. Enter a name with at least 2 characters and one letter.");
}

        // Improvement 1: Validate rental price
        decimal price = ReadRentalPrice(type);

        string registration;
        while (true)
        {
            registration = ReadText("Registration number: ").ToUpper();
            if (registration.Length > 0 && !service.RegistrationExists(registration))
                break;
            Console.WriteLine("Registration number is required and must be unique.");
        }

        Vehicle? vehicle = null;

        if (type == 1)
        {
            int seats = ReadPositiveInt("Number of seats: ");
            string fuel = ReadRequired("Fuel type: ");

            // Accept yes or y
            bool ac = ReadYesNo("AC available (yes/no): ");

            vehicle = new Car(id, name, price, registration, seats, fuel, ac);
        }
        else if (type == 2)
        {
            int engine = ReadPositiveInt("Engine capacity (cc): ");

            bool helmet = ReadYesNo("Helmet available (yes/no): ");

            decimal mileage = ReadPositiveDecimal("Mileage: ");

            vehicle = new Bike(id, name, price, registration, engine, helmet, mileage);
        }
        else if (type == 3)
        {
            decimal capacity = ReadPositiveDecimal("Loading capacity: ");

            int wheels = ReadPositiveInt("Number of wheels: ");

            decimal maximumLoad = ReadPositiveDecimal("Maximum load: ");

            vehicle = new Truck(id, name, price, registration, capacity, wheels, maximumLoad);
        }

        if (vehicle != null)
        {
            service.AddVehicle(vehicle);

            Console.WriteLine("Vehicle added successfully. ID: " + vehicle.VehicleId);
        }
    }
    static decimal ReadRentalPrice(int type)
{
    decimal minimumPrice;
    decimal maximumPrice;
    string vehicleType;

    switch (type)
    {
        case 1:
            vehicleType = "Car";
            minimumPrice = 500;
            maximumPrice = 10000;
            break;

        case 2:
            vehicleType = "Bike";
            minimumPrice = 200;
            maximumPrice = 5000;
            break;

        case 3:
            vehicleType = "Truck";
            minimumPrice = 1500;
            maximumPrice = 20000;
            break;

        default:
            Console.WriteLine("Invalid vehicle type.");
            return 0;
    }

    decimal price;

    while (true)
    {
        Console.Write($"Enter {vehicleType} rental price per day (₹{minimumPrice} - ₹{maximumPrice}): ");

        if (decimal.TryParse(ReadLine(), out price) &&
            price >= minimumPrice &&
            price <= maximumPrice)
        {
            return price;
        }

        Console.WriteLine($"Invalid price. Enter an amount between ₹{minimumPrice} and ₹{maximumPrice}.");
    }
}

    // Register customer
    static void RegisterCustomer(RentalService service)
    {
        Customer customer = new();

        string name = ReadRequired("Customer name: ");
        string email;

while (true)
{
    Console.Write("Email: ");
    email = ReadLine();

    if (System.Text.RegularExpressions.Regex.IsMatch(
        email,
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
    {
        break;
    }

    Console.WriteLine("Invalid email. Enter a valid email address.");
}
        string phoneNumber;

while (true)
{
    Console.Write("Enter Phone Number: ");
    phoneNumber = ReadLine();

    if (phoneNumber.Length == 10 &&
        phoneNumber.All(char.IsDigit))
    {
        break;
    }

    Console.WriteLine("Invalid phone number. Enter exactly 10 digits.");
}
        int age;

while (true)
{
    age = ReadInt("Enter Age: ");

    if (age >= 18 && age <= 100)
        break;

    Console.WriteLine("Invalid age. Enter age between 18 and 100.");
}
        string city = ReadRequired("City: ");

        // Named arguments in normal order
        customer.RegisterCustomer(
            customerName: name,
            email: email,
            phoneNumber: phoneNumber,
            age: age,
            city: city
        );

        // Improvement 3: Validate customer PIN
        string pin;

        while (true)
        {
            pin = ReadPin("Set sample 4-digit PIN (will not be displayed): ");

            if (pin.Length == 4 && pin.All(char.IsDigit))
                break;

            Console.WriteLine("Invalid PIN. Please enter exactly four digits.");
        }

        customer.CustomerPin = pin;

        service.AddCustomer(customer);
    }

    // Search vehicle
    static void SearchVehicle(RentalService service)
    {
        Console.WriteLine("1. Search by ID  2. Search by name  3. Search by maximum daily price");

        int option = ReadInt("Choose search type: ");

        if (option < 1 || option > 3)
        {
            Console.WriteLine("Invalid search type.");
            return;
        }

        Vehicle? vehicle = option switch
        {
            1 => service.SearchVehicle(ReadInt("Vehicle ID: ")),
            2 => service.SearchVehicle(ReadText("Vehicle name: ")),
            3 => service.SearchVehicle(ReadDecimal("Maximum price: ")),
            _ => null
        };

        if (vehicle == null)
            Console.WriteLine("Vehicle not found.");
        else
            vehicle.DisplayVehicleDetails();
    }

    // Book vehicle
    static void BookVehicle(RentalService service)
    {
        int id = ReadInt("Vehicle ID: ");

        Vehicle? selected = service.SearchVehicle(id);
        if (selected == null || !selected.IsAvailable)
        {
            Console.WriteLine(selected == null ? "Vehicle not found." : "Vehicle is not available.");
            return;
        }

        string name = ReadRequired("Customer name: ");

        int days;

        do
        {
            days = ReadInt("Rental days: ");

            if (!Vehicle.ValidateRentalDays(days))
                Console.WriteLine("Rental days must be between 1 and 30.");

        } while (!Vehicle.ValidateRentalDays(days));

        // Accept yes/y and no/n
        bool insurance = ReadYesNo("Extra insurance required? (yes/no): ");

        // Improvement 2: Validate discount percentage
        decimal discount = ReadDiscount();

        service.BookVehicle(
            vehicleId: id,
            customerName: name,
            rentalDays: days,
            insuranceRequired: insurance,
            discountPercentage: discount
        );
    }

    // Calculate rental bill
    static void CalculateBillDemo(RentalService service)
    {
        decimal price = ReadPositiveDecimal("Rental price per day: ");

        int days;

        do
        {
            days = ReadInt("Rental days: ");

            if (!Vehicle.ValidateRentalDays(days))
                Console.WriteLine("Rental days must be between 1 and 30.");

        } while (!Vehicle.ValidateRentalDays(days));

        service.CalculateRentalBill(
            price,
            days,
            out decimal baseAmount,
            out decimal gst,
            out decimal finalAmount
        );

        Console.WriteLine($"Base Rental Amount : Rs. {baseAmount:F2}");
        Console.WriteLine($"GST Amount         : Rs. {gst:F2}");
        Console.WriteLine($"Final Amount       : Rs. {finalAmount:F2}");
    }

    // Demonstrate all C# concepts
    static void DemonstrateConcepts(RentalService service, List<Vehicle> vehicles)
    {
        static void Title(string text) => Console.WriteLine($"\n--- {text} ---");

        Title("Constructors and chaining");
        Vehicle defaultVehicle = new Vehicle();
        Vehicle twoParameter = new Vehicle(990, "Constructor Demo");

        Title("Instance fields are separate, static fields are shared");
        Console.WriteLine($"{defaultVehicle.VehicleName} | {twoParameter.VehicleName}");
        Console.WriteLine($"Total vehicles (shared): {Vehicle.totalVehicles}");

        Title("Read-write validation and UpdateRentalPrice");
        twoParameter.UpdateRentalPrice(-50m);
        twoParameter.UpdateRentalPrice(250m);
        Console.WriteLine($"Price is now Rs. {twoParameter.RentalPricePerDay}");
        // twoParameter.RegistrationNumber = "X";  // error CS8852: init-only
        // twoParameter.VehicleId = 5;             // error CS0200: read-only

        Title("Write-only property");
        Customer pinCustomer = new() { CustomerPin = "1234" };
        Console.WriteLine("PIN stored (not displayed).");

        Title("Named arguments in different orders");
        pinCustomer.RegisterCustomer(customerName: "Ravi Kumar", email: "ravi@example.com",
            phoneNumber: "9876543210", age: 25, city: "Vijayawada");
        pinCustomer.RegisterCustomer(city: "Guntur", age: 30, phoneNumber: "9123456780",
            email: "sita@example.com", customerName: "Sita");

        Title("out parameter");
        service.CalculateRentalBill(1000m, 5, out decimal baseAmount, out decimal gst, out decimal total);
        Console.WriteLine($"Base: Rs. {baseAmount:0.##}  GST: Rs. {gst:0.##}  Final: Rs. {total:0.##}");

        Title("in parameter");
        decimal price = 1000m;
        service.DisplayRentalPrice(in price);

        Title("params: 0, 2, 3 and 5 arguments");
        Console.WriteLine(service.CalculateTotalAdditionalCharges());
        Console.WriteLine(service.CalculateTotalAdditionalCharges(100m, 500m));
        Console.WriteLine(service.CalculateTotalAdditionalCharges(100m, 500m, 200m));
        Console.WriteLine(service.CalculateTotalAdditionalCharges(100m, 200m, 300m, 400m, 500m));

        Title("Method overloading");
        service.DemonstrateOverloads();

        Title("Optional parameters: all arguments (sample invoice)");
        service.BookVehicle(101, "Ravi Kumar", 3, false, 10m);
        Title("Optional parameters: required only");
        service.BookVehicle(102, "Sita");
        Title("Optional parameters with named arguments");
        service.BookVehicle(201, "Kiran", discountPercentage: 5m, rentalDays: 2);

        Title("Implicit casting");
        byte small = 10;
        int fromByte = small;
        int number = 25;
        long toLong = number;
        double toDouble = number;
        char letter = 'A';
        int code = letter;
        Console.WriteLine($"byte {small} -> int {fromByte}\nint {number} -> long {toLong}\nint {number} -> double {toDouble:F1}\nchar {letter} -> int {code}");

        Title("Explicit casting");
        double real = 45.89;
        decimal money = 99.75m;
        long large = 3000000000L;
        int ascii = 66;
        Console.WriteLine($"double {real} -> int {(int)real} (fraction lost)");
        Console.WriteLine($"decimal {money} -> int {(int)money} (fraction lost)");
        Console.WriteLine($"long {large} -> int {unchecked((int)large)} (data lost)");
        Console.WriteLine($"int {ascii} -> char {(char)ascii}");

        Title("Upcasting and runtime polymorphism");
        Vehicle[] references = { vehicles[0], vehicles[2], vehicles[4] };
        foreach (Vehicle v in references)
            Console.WriteLine($"{v.GetType().Name}: 2 days = Rs. {v.CalculateRental(2):0.##}");

        Title("Safe downcasting");
        foreach (Vehicle v in references)
        {
            if (v is Car car)
            {
                Console.WriteLine($"Seats: {car.NumberOfSeats}");
                car.ShowCarFeatures();
            }
            else if (v is Bike bike)
            {
                Console.WriteLine($"Engine: {bike.EngineCapacity} cc");
                bike.ShowHelmetStatus();
            }
            else if (v is Truck truck)
            {
                Console.WriteLine($"Wheels: {truck.NumberOfWheels}");
                truck.ShowLoadStatus();
            }
        }
        Console.WriteLine(references[1] is Car ? "It is a Car" : "Bike is not a Car: cast skipped, no InvalidCastException");

        Title("Computed properties and this keyword");
        vehicles[1].RentalDays = 3;
        Console.WriteLine($"TotalRentalAmount: Rs. {vehicles[1].TotalRentalAmount:0.##}  GSTAmount: Rs. {vehicles[1].GSTAmount:0.##}");
        vehicles[1].DisplayUsingThis();

        Title("Copy constructor");
        new Vehicle(vehicles[0]).DisplayVehicleDetails();

        Title("Private constructor");
        RentalConfiguration configuration = RentalConfiguration.CreateConfiguration();
        // new RentalConfiguration();  // error CS0122: constructor is private
        Console.WriteLine($"Late return fee: Rs. {configuration.LateReturnFee}");

        Title("Statistics");
        Vehicle.DisplayStatistics();
    }
}