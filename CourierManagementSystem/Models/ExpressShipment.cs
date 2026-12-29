using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    public class ExpressShipment : DomesticShipment, ITrackable, IDeliverable
    {
        public string PriorityLevel { get; set; }
        public int ExpectedDeliveryHours { get; set; }

        public ExpressShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            decimal weight,
            double distance,
            string state,
            string priorityLevel,
            int expectedDeliveryHours)
            : base(
                shipmentId,
                senderName,
                receiverName,
                source,
                destination,
                weight,
                distance,
                state)
        {
            PriorityLevel = priorityLevel;
            ExpectedDeliveryHours = expectedDeliveryHours;
        }

        // Domestic charge + Express surcharge
        public override decimal CalculateDeliveryCharge()
        {
            return base.CalculateDeliveryCharge() + 200m;
        }

        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine($"Priority Level          : {PriorityLevel}");
            Console.WriteLine($"Expected Delivery Hours : {ExpectedDeliveryHours}");
            Console.WriteLine("Express Delivery Charge  : Rs. 200");
        }

        // Override inherited tracking method
        public override void TrackShipment()
        {
            Console.WriteLine($"Tracking Express Shipment: {ShipmentId}");
            Console.WriteLine($"Current Status: {DeliveryStatus}");
            Console.WriteLine($"Current Location: {GetCurrentLocation()}");
        }

        // Override inherited location method
        public override string GetCurrentLocation()
        {
            return DeliveryStatus == "Delivered"
                ? Destination
                : Source;
        }

        // Override inherited delivery method
        public override void DeliverShipment()
        {
            DeliveryStatus = "Delivered";
            Console.WriteLine(
                "Express shipment delivered successfully.");
        }

        public override void UpdateDeliveryStatus()
        {
            DeliveryStatus = "In Transit";
            Console.WriteLine(
                "Express shipment status updated to In Transit.");
        }
    }
}