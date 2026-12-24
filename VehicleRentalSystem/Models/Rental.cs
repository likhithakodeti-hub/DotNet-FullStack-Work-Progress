namespace VehicleRentalSystem.Models;

public class Rental
{
    public int BookingId { get; set; }
    public Customer Customer { get; set; }
    public Vehicle Vehicle { get; set; }
    public int RentalDays { get; set; }
    public decimal AdditionalCharges { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal BaseAmount { get; set; }
    public decimal GSTAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public bool IsReturned { get; set; }

    public Rental(int bookingId, Customer customer, Vehicle vehicle, int rentalDays,
        decimal additionalCharges, decimal discountPercentage, decimal baseAmount, decimal gstAmount, decimal finalAmount)
    {
        BookingId = bookingId;
        Customer = customer;
        Vehicle = vehicle;
        RentalDays = rentalDays;
        AdditionalCharges = additionalCharges;
        DiscountPercentage = discountPercentage;
        BaseAmount = baseAmount;
        GSTAmount = gstAmount;
        FinalAmount = finalAmount;
    }
}
