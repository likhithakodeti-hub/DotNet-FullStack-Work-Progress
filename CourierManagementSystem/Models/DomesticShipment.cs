using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    public class DomesticShipment : Shipment, ITrackable, IDeliverable
    {
        public double Distance { get; set; }
        public string State { get; set; }

        public DomesticShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            decimal weight,
            double distance,
            string state)
            : base(
                shipmentId,
                senderName,
                receiverName,
                source,
                destination,
                weight)
        {
            Distance = distance;
            State = state;
        }

        public override decimal CalculateDeliveryCharge()
        {
            return Weight * 50m;
        }

        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine($"Distance        : {Distance} km");
            Console.WriteLine($"State           : {State}");
            Console.WriteLine($"Delivery Charge : Rs. {CalculateDeliveryCharge()}");
        }

        // Virtual method for inheritance and overriding
        public virtual void TrackShipment()
        {
            Console.WriteLine($"Tracking Domestic Shipment: {ShipmentId}");
            Console.WriteLine($"Current Status: {DeliveryStatus}");
            Console.WriteLine($"Current Location: {GetCurrentLocation()}");
        }

        // Virtual method for inheritance and overriding
        public virtual string GetCurrentLocation()
        {
            return DeliveryStatus == "Delivered"
                ? Destination
                : Source;
        }

        // Virtual method for inheritance and overriding
        public virtual void DeliverShipment()
        {
            DeliveryStatus = "Delivered";
            Console.WriteLine("Domestic shipment delivered successfully.");
        }

        public override void UpdateDeliveryStatus()
        {
            DeliveryStatus = "In Transit";
            Console.WriteLine(
                "Domestic shipment status updated to In Transit.");
        }
    }
}