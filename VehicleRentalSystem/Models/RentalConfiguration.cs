namespace VehicleRentalSystem.Models;

public class RentalConfiguration
{
    public decimal DefaultDiscount { get; private set; }
    public decimal LateReturnFee { get; private set; }

    private RentalConfiguration()
    {
        DefaultDiscount = 0m;
        LateReturnFee = 250m;
    }

    public static RentalConfiguration CreateConfiguration() => new RentalConfiguration();
}
