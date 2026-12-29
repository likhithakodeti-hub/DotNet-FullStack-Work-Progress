using System;

namespace CourierManagement.Models
{
    public class Shipment
    {
        // Properties
        public string ShipmentId { get; set; }
        public string SenderName { get; set; }
        public string ReceiverName { get; set; }
        public string Source { get; set; }
        public string Destination { get; set; }
        public decimal Weight { get; set; }
        public DateTime BookingDate { get; set; }
        public string DeliveryStatus { get; set; }

        // Package dimensions property
        public PackageDimensions? Dimensions { get; set; }

        // Constructor
        public Shipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            decimal weight)
        {
            ShipmentId = shipmentId;
            SenderName = senderName;
            ReceiverName = receiverName;
            Source = source;
            Destination = destination;
            Weight = weight;
            BookingDate = DateTime.Now;
            DeliveryStatus = "Booked";
            Dimensions = null;
        }

        // Set package dimensions
        public void SetPackageDimensions(PackageDimensions dimensions)
        {
            Dimensions = dimensions;
        }

        // Display common shipment details
        public virtual void DisplayShipmentDetails()
        {
            Console.WriteLine("\n===== SHIPMENT DETAILS =====");

            Console.WriteLine($"Shipment ID     : {ShipmentId}");
            Console.WriteLine($"Sender Name     : {SenderName}");
            Console.WriteLine($"Receiver Name   : {ReceiverName}");
            Console.WriteLine($"Source          : {Source}");
            Console.WriteLine($"Destination     : {Destination}");
            Console.WriteLine($"Package Weight  : {Weight} kg");
            Console.WriteLine($"Booking Date    : {BookingDate}");
            Console.WriteLine($"Delivery Status : {DeliveryStatus}");

            // Display dimensions if available
            if (Dimensions.HasValue)
            {
                Dimensions.Value.DisplayDimensions();
            }
            else
            {
                Console.WriteLine("Package dimensions not provided.");
            }
        }

        // Virtual method for delivery charge
        public virtual decimal CalculateDeliveryCharge()
        {
            return 0m;
        }

        // Update shipment status
        public virtual void UpdateDeliveryStatus()
        {
            DeliveryStatus = "In Transit";

            Console.WriteLine("Shipment status updated to In Transit.");
        }
    }
}