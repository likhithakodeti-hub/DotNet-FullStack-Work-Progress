
namespace VehicleRentalSystem.Models;

public class Customer
{
    private string customerPin = "";

    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";

    public string PhoneNumber { get; set; } = "";

    // Write-only property
    public string CustomerPin
    {
        set
        {
            if (value.Length == 4 && value.All(char.IsDigit))
                customerPin = value;
            else
                Console.WriteLine("Invalid PIN. Enter exactly four digits.");
        }
    }

    public Customer() { }

    public Customer(string customerName, string email, string phoneNumber)
    {
        CustomerName = customerName;
        CustomerEmail = email;
        PhoneNumber = phoneNumber;
    }

    public void RegisterCustomer(
        string customerName,
        string email,
        string phoneNumber,
        int age,
        string city)
    {
        if (age < 18 || age > 100)
        {
            Console.WriteLine("Invalid age. Enter an age between 18 and 100.");
            return;
        }

        if (phoneNumber.Length != 10 || !phoneNumber.All(char.IsDigit))
        {
            Console.WriteLine("Invalid phone number. Enter exactly 10 digits.");
            return;
        }

        CustomerName = customerName;
        CustomerEmail = email;
        PhoneNumber = phoneNumber;

        Console.WriteLine(
            $"Customer registered: {CustomerName}, {CustomerEmail}, {PhoneNumber}, Age: {age}, City: {city}");
    }
}
