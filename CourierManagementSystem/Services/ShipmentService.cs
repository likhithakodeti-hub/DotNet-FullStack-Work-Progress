using System;
using CourierManagement.Models;
using CourierManagement.Exceptions;

namespace CourierManagement.Services
{
    public class ShipmentService
    {
        // Shipment array
        private Shipment?[] shipments = new Shipment[100];
        private int shipmentCount = 0;

        // Tracking Details record array
        private TrackingDetails?[] trackingRecords = new TrackingDetails[100];
        private int trackingCount = 0;

        // Daily booking limit
        private int dailyBookingCount = 0;
        private DateTime bookingDate = DateTime.Today;

        // Customer array
        private Customer?[] customers = new Customer[100];
        private int customerCount = 0;

        // Check whether Customer ID already exists
        public bool CustomerIdExists(int customerId)
        {
            foreach (Customer? customer in customers)
            {
                if (customer != null &&
                    customer.CustomerId == customerId)
                {
                    return true;
                }
            }

            return false;
        }

        // Register customer
        public void RegisterCustomer(Customer customer)
        {
            if (customerCount >= customers.Length)
            {
                Console.WriteLine("Customer storage is full.");
                return;
            }

            if (CustomerIdExists(customer.CustomerId))
            {
                Console.WriteLine(
                    "Customer ID already exists. Registration failed."
                );
                return;
            }

            customers[customerCount] = customer;
            customerCount++;

            Console.WriteLine("Customer registered successfully!");
        }

        // Display all customers
        public void DisplayAllCustomers()
        {
            if (customerCount == 0)
            {
                Console.WriteLine("No customers registered.");
                return;
            }

            for (int i = 0; i < customerCount; i++)
            {
                Console.WriteLine(customers[i]);
            }
        }

        // Find customer
        public Customer FindCustomer(int customerId)
        {
            foreach (Customer? customer in customers)
            {
                if (customer != null &&
                    customer.CustomerId == customerId)
                {
                    return customer;
                }
            }

            throw new Exception("Customer not found.");
        }

        // Add shipment
        public void AddShipment(Shipment shipment)
        {
            // Validate shipment details
            ValidateShipmentDetails(
                shipment.Weight,
                shipment.Source,
                shipment.Destination
            );

            // Reset daily count if date changes
            if (bookingDate.Date != DateTime.Today)
            {
                dailyBookingCount = 0;
                bookingDate = DateTime.Today;
            }

            // Check daily booking limit
            if (dailyBookingCount >= 20)
            {
                throw new DeliveryLimitExceededException(
                    "Daily shipment booking limit exceeded."
                );
            }

            // Check shipment array capacity
            if (shipmentCount >= shipments.Length)
            {
                Console.WriteLine("Shipment storage is full.");
                return;
            }

            // Check tracking array capacity
            if (trackingCount >= trackingRecords.Length)
            {
                Console.WriteLine("Tracking storage is full.");
                return;
            }

            // Store shipment
            shipments[shipmentCount] = shipment;
            shipmentCount++;

            // Create and store TrackingDetails record
            TrackingDetails tracking = new TrackingDetails(
                shipment.ShipmentId,
                shipment.Source,
                shipment.DeliveryStatus,
                DateTime.Now
            );

            trackingRecords[trackingCount] = tracking;
            trackingCount++;

            dailyBookingCount++;

            Console.WriteLine("Shipment added successfully.");
            Console.WriteLine("Tracking record created successfully.");
        }

        // Find shipment
        public Shipment FindShipment(string shipmentId)
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null &&
                    shipment.ShipmentId.Equals(
                        shipmentId,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return shipment;
                }
            }

            throw new ShipmentNotFoundException(
                "Shipment not found. Please enter a valid shipment ID."
            );
        }

        // Find tracking record
        public TrackingDetails FindTrackingDetails(string trackingId)
        {
            foreach (TrackingDetails? tracking in trackingRecords)
            {
                if (tracking != null &&
                    tracking.TrackingId.Equals(
                        trackingId,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return tracking;
                }
            }

            throw new ShipmentNotFoundException(
                "Tracking details not found for this shipment."
            );
        }

        // Display tracking details
        public void DisplayTrackingDetails(string trackingId)
        {
            TrackingDetails tracking = FindTrackingDetails(trackingId);

            Console.WriteLine("\n===== TRACKING DETAILS =====");
            Console.WriteLine($"Tracking ID      : {tracking.TrackingId}");
            Console.WriteLine($"Current Location : {tracking.CurrentLocation}");
            Console.WriteLine($"Delivery Status  : {tracking.DeliveryStatus}");
            Console.WriteLine($"Last Updated     : {tracking.UpdatedDate}");
        }

        // Update tracking record using record with expression
        private void UpdateTrackingRecord(
            string trackingId,
            string newStatus)
        {
            for (int i = 0; i < trackingCount; i++)
            {
                if (trackingRecords[i] != null &&
                    trackingRecords[i]!.TrackingId.Equals(
                        trackingId,
                        StringComparison.OrdinalIgnoreCase))
                {
                    trackingRecords[i] = trackingRecords[i]! with
                    {
                        // A delivered package is now at its destination
                        CurrentLocation = newStatus == "Delivered"
                            ? FindShipment(trackingId).Destination
                            : trackingRecords[i]!.CurrentLocation,
                        DeliveryStatus = newStatus,
                        UpdatedDate = DateTime.Now
                    };

                    return;
                }
            }
        }

        // Validate shipment details using custom exceptions
        public void ValidateShipmentDetails(
            decimal weight,
            string source,
            string destination)
        {
            if (weight <= 0 || weight > 50)
            {
                throw new InvalidWeightException(
                    "Package weight must be greater than 0 and not exceed 50 kg."
                );
            }

            if (string.IsNullOrWhiteSpace(source) ||
                string.IsNullOrWhiteSpace(destination) ||
                source.Equals(
                    destination,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDestinationException(
                    "Please provide a valid shipment destination."
                );
            }
        }

        // Display all shipments
        public void DisplayAllShipments()
        {
            if (shipmentCount == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.DisplayShipmentDetails();
                    Console.WriteLine("----------------------------");
                }
            }
        }

        // Update shipment status
        public void UpdateShipmentStatus(
            string shipmentId,
            string newStatus)
        {
            Shipment shipment = FindShipment(shipmentId);

            string[] validStatuses =
            {
                "Booked",
                "In Transit",
                "Out for Delivery",
                "Delivered",
                "Cancelled"
            };

            bool isValid = false;

            foreach (string status in validStatuses)
            {
                if (status.Equals(
                    newStatus,
                    StringComparison.OrdinalIgnoreCase))
                {
                    newStatus = status;
                    isValid = true;
                    break;
                }
            }

            if (!isValid)
            {
                throw new ArgumentException("Invalid delivery status.");
            }

            shipment.DeliveryStatus = newStatus;

            // Update corresponding tracking record
            UpdateTrackingRecord(shipmentId, newStatus);

            Console.WriteLine(
                $"Shipment {shipmentId} status updated to {newStatus}."
            );

            Console.WriteLine("Tracking record updated successfully.");
        }

        // Cancel shipment
        public void CancelShipment(string shipmentId)
        {
            Shipment shipment = FindShipment(shipmentId);

            if (shipment.DeliveryStatus == "Delivered")
            {
                Console.WriteLine(
                    "Delivered shipments cannot be cancelled."
                );
                return;
            }

            if (shipment.DeliveryStatus == "Cancelled")
            {
                Console.WriteLine(
                    "This shipment is already cancelled."
                );
                return;
            }

            shipment.DeliveryStatus = "Cancelled";

            // Update corresponding tracking record
            UpdateTrackingRecord(shipmentId, "Cancelled");

            Console.WriteLine(
                $"Shipment {shipmentId} cancelled successfully."
            );

            Console.WriteLine("Tracking record updated successfully.");
        }

        // Method overloading - first version
        public decimal CalculateCharge(double weight)
        {
            return (decimal)weight * 50m;
        }

        // Method overloading - second version
        public decimal CalculateCharge(double weight, double distance)
        {
            return ((decimal)weight * 50m) +
                   ((decimal)distance * 2m);
        }

        // Method overloading - third version
        public decimal CalculateCharge(
            double weight,
            double distance,
            decimal insuranceCharge)
        {
            return ((decimal)weight * 50m) +
                   ((decimal)distance * 2m) +
                   insuranceCharge;
        }

        // Calculate invoice using a named tuple
        public (decimal Subtotal, decimal GSTAmount, decimal FinalAmount)
            CalculateShipmentBill(
                decimal deliveryCharge,
                decimal insuranceCharge,
                decimal customsCharge)
        {
            decimal subtotal =
                deliveryCharge + insuranceCharge + customsCharge;

            decimal gstAmount = subtotal * 0.18m;

            decimal finalAmount = subtotal + gstAmount;

            return (subtotal, gstAmount, finalAmount);
        }

        // Get shipment statistics using a named tuple
        public (
            int TotalShipments,
            int DeliveredShipments,
            int PendingShipments,
            int CancelledShipments
        ) GetShipmentStatistics()
        {
            int delivered = 0;
            int pending = 0;
            int cancelled = 0;

            foreach (Shipment? shipment in shipments)
            {
                if (shipment == null)
                {
                    continue;
                }

                switch (shipment.DeliveryStatus)
                {
                    case "Delivered":
                        delivered++;
                        break;

                    case "Cancelled":
                        cancelled++;
                        break;

                    default:
                        pending++;
                        break;
                }
            }

            return (
                shipmentCount,
                delivered,
                pending,
                cancelled
            );
        }
    }
}