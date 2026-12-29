using System;
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    public class InternationalShipment : Shipment,
        ITrackable, IInsurable, IDeliverable
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsCharge { get; set; }
        public decimal InternationalShippingCharge { get; set; }

        public InternationalShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            decimal weight,
            string destinationCountry,
            decimal customsCharge,
            decimal internationalShippingCharge)
            : base(
                shipmentId,
                senderName,
                receiverName,
                source,
                destination,
                weight)
        {
            DestinationCountry = destinationCountry;
            CustomsCharge = customsCharge;
            InternationalShippingCharge = internationalShippingCharge;
        }

        public override decimal CalculateDeliveryCharge()
        {
            return (Weight * 500m) + CustomsCharge;
        }

        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Charge      : Rs. {CustomsCharge}");
            Console.WriteLine($"Shipping Charge     : Rs. {InternationalShippingCharge}");
            Console.WriteLine($"Delivery Charge     : Rs. {CalculateDeliveryCharge()}");
        }

        public void TrackShipment()
        {
            Console.WriteLine($"Tracking Shipment: {ShipmentId}");
            Console.WriteLine($"Current Status: {DeliveryStatus}");
            Console.WriteLine($"Current Location: {GetCurrentLocation()}");
        }

        public string GetCurrentLocation()
        {
            return DeliveryStatus == "Delivered"
                ? Destination
                : Source;
        }

        public decimal CalculateInsurance()
        {
            return Weight * 10m;
        }

        public void DisplayInsuranceDetails()
        {
            Console.WriteLine("\n===== INSURANCE DETAILS =====");
            Console.WriteLine($"Shipment ID      : {ShipmentId}");
            Console.WriteLine($"Insurance Amount : Rs. {CalculateInsurance()}");
        }

        public void DeliverShipment()
        {
            DeliveryStatus = "Delivered";
            Console.WriteLine("International shipment delivered successfully.");
        }

        public override void UpdateDeliveryStatus()
        {
            DeliveryStatus = "In Transit";
            Console.WriteLine("International shipment status updated to In Transit.");
        }
    }
}