
namespace CourierManagement.Models
{
    public record Customer(
        int CustomerId,
        string CustomerName,
        string Email,
        string PhoneNumber,
        string Address
    );
}
