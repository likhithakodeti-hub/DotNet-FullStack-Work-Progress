using System;
using CourierManagement.Interfaces;
using CourierManagement.Models;

namespace CourierManagement.Services
{
    public class DeliveryService
    {
        // Track shipment using interface reference
        public void TrackShipment(ITrackable shipment)
        {
            // TrackShipment() already displays the current location
            shipment.TrackShipment();
        }

        // Deliver shipment using interface reference
        public void DeliverShipment(IDeliverable shipment)
        {
            shipment.DeliverShipment();
        }

        // Update shipment status using interface reference
        public void UpdateShipmentStatus(IDeliverable shipment)
        {
            shipment.UpdateDeliveryStatus();
        }

        // Display tracking information using a dynamic parameter
        public void DisplayTrackingInformation(dynamic value)
        {
            try
            {
                Console.WriteLine($"Value: {value}");
                Console.WriteLine($"Runtime Type: {value.GetType().Name}");
            }
            catch (NullReferenceException)
            {
                Console.WriteLine("Value is null.");
            }
        }

        // Demonstrate Dynamic Types
        public void DemonstrateDynamicTypes()
        {
            Console.WriteLine("\n===== DYNAMIC TYPE DEMONSTRATION =====");

            dynamic value;

            value = 101;
            DisplayTrackingInformation(value);

            value = "Courier Management System";
            DisplayTrackingInformation(value);

            value = new TrackingDetails(
                "TRK101",
                "Vijayawada",
                "In Transit",
                DateTime.Now
            );

            DisplayTrackingInformation(value);

            value = true;
            DisplayTrackingInformation(value);

            // Difference between var and dynamic
            Console.WriteLine("\n===== VAR VS DYNAMIC =====");

            var varValue = 100;
            dynamic dynamicValue = 100;

            Console.WriteLine($"Var value: {varValue}");
            Console.WriteLine($"Var type: {varValue.GetType().Name}");

            Console.WriteLine($"Dynamic value: {dynamicValue}");
            Console.WriteLine($"Dynamic type: {dynamicValue.GetType().Name}");

            // Dynamic can hold different types at runtime
            dynamicValue = "Hello C#";

            Console.WriteLine($"Updated Dynamic value: {dynamicValue}");
            Console.WriteLine($"Updated Dynamic type: {dynamicValue.GetType().Name}");

            // Runtime exception using invalid dynamic member
            Console.WriteLine("\n===== DYNAMIC RUNTIME EXCEPTION =====");

            try
            {
                dynamic invalidValue = 100;

                Console.WriteLine(invalidValue.InvalidProperty);
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException ex)
            {
                Console.WriteLine(
                    "RuntimeBinderException: " + ex.Message
                );
            }

            Console.WriteLine("\nDynamic demonstration completed.");
        }

        // Demonstrate Built-in Exceptions
        public void DemonstrateBuiltInExceptions()
        {
            Console.WriteLine("\n===== BUILT-IN EXCEPTION DEMONSTRATION =====");

            // 1. FormatException: text instead of package weight
            try
            {
                decimal weight = decimal.Parse("abc");
            }
            catch (FormatException)
            {
                Console.WriteLine("FormatException: Package weight must be a number.");
            }

            // 2. OverflowException: number beyond the int range
            try
            {
                int number = int.Parse("999999999999999999999");
            }
            catch (OverflowException)
            {
                Console.WriteLine("OverflowException: Number is too large.");
            }

            // 3. DivideByZeroException: integer delivery charge divided by zero
            try
            {
                int deliveryCharge = 500;
                int packageCount = 0;
                int chargePerPackage = deliveryCharge / packageCount;
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("DivideByZeroException: Cannot divide the delivery charge by zero.");
            }

            // 4. NullReferenceException: uninitialized shipment reference
            try
            {
                Shipment? shipment = null;
                shipment!.DisplayShipmentDetails();
            }
            catch (NullReferenceException)
            {
                Console.WriteLine("NullReferenceException: Shipment is not initialized.");
            }

            // 5. IndexOutOfRangeException: invalid shipment array index
            try
            {
                Shipment[] shipmentArray = new Shipment[3];
                Shipment shipment = shipmentArray[5];
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("IndexOutOfRangeException: Invalid shipment index.");
            }

            // 6. FileNotFoundException: report file does not exist
            try
            {
                string report = System.IO.File.ReadAllText("missing_shipment_report.txt");
            }
            catch (System.IO.FileNotFoundException)
            {
                Console.WriteLine("FileNotFoundException: Shipment report not found.");
            }

            // 7. ArgumentException: invalid argument passed to a method
            try
            {
                CreateTrackingDetails("", "Vijayawada", "Booked");
            }
            catch (ArgumentException ex) when (ex.ParamName == "trackingId")
            {
                // Exception filter: runs only for an invalid tracking ID
                Console.WriteLine("ArgumentException: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Exception demonstration completed.");
            }
        }

        // Demonstrate PackageDimensions Struct
        public void DemonstratePackageDimensions()
        {
            Console.WriteLine("\n===== PACKAGE DIMENSIONS DEMO =====");

            // Create the original struct object
            PackageDimensions original = new PackageDimensions(
                30, 20, 10
            );

            Console.WriteLine("\nOriginal Package:");
            original.DisplayDimensions();

            // Copy the original struct
            PackageDimensions copied = original;

            // Modify only the copied struct
            copied.Length = 50;

            Console.WriteLine("\nCopied Package After Modification:");
            copied.DisplayDimensions();

            Console.WriteLine("\nOriginal Package After Copy Modification:");
            original.DisplayDimensions();
        }

        // Demonstrate Customer Records
        public void DemonstrateCustomerRecords()
        {
            Console.WriteLine("\n===== CUSTOMER RECORD DEMONSTRATION =====");

            // Two customers with identical values
            Customer customer1 = new Customer(
                101,
                "Ravi Kumar",
                "ravi.kumar@gmail.com",
                "9876543210",
                "Vijayawada"
            );

            Customer customer2 = new Customer(
                101,
                "Ravi Kumar",
                "ravi.kumar@gmail.com",
                "9876543210",
                "Vijayawada"
            );

            Console.WriteLine($"Customer 1: {customer1.CustomerName}, {customer1.Address}");
            Console.WriteLine($"Customer 2: {customer2.CustomerName}, {customer2.Address}");

            // Value-based equality
            Console.WriteLine($"\nRecord Equality: {customer1 == customer2}");

            // Display record using ToString()
            Console.WriteLine($"\n{customer1.ToString()}");

            // Modified copy using the with expression
            Customer updatedCustomer = customer1 with
            {
                Address = "Hyderabad"
            };

            // The original record remains unchanged
            Console.WriteLine($"\nOriginal Address: {customer1.Address}");
            Console.WriteLine($"Updated Address: {updatedCustomer.Address}");
        }

        // Demonstrate Billing using Tuple
        public void DemonstrateBilling(ShipmentService service)
        {
            Console.WriteLine("\n===== BILLING DEMONSTRATION =====");

            decimal deliveryCharge = 500m;
            decimal insuranceCharge = 100m;
            decimal customsCharge = 200m;

            // Call CalculateShipmentBill() and deconstruct the tuple
            var (subtotal, gst, total) =
                service.CalculateShipmentBill(
                    deliveryCharge,
                    insuranceCharge,
                    customsCharge
                );

            Console.WriteLine($"Delivery Charge  : Rs. {deliveryCharge}");
            Console.WriteLine($"Insurance Charge : Rs. {insuranceCharge}");
            Console.WriteLine($"Customs Charge   : Rs. {customsCharge}");
            Console.WriteLine($"Subtotal         : Rs. {subtotal}");
            Console.WriteLine($"GST (18%)        : Rs. {gst}");
            Console.WriteLine($"Final Amount     : Rs. {total}");
        }

        // Demonstrate Shipment Statistics using Tuple
        public void DemonstrateShipmentStatistics(ShipmentService service)
        {
            Console.WriteLine("\n===== SHIPMENT STATISTICS =====");

            // Get shipment statistics
            var statistics = service.GetShipmentStatistics();

            // Access tuple values by their names
            Console.WriteLine($"Total Shipments     : {statistics.TotalShipments}");
            Console.WriteLine($"Delivered Shipments : {statistics.DeliveredShipments}");
            Console.WriteLine($"Pending Shipments   : {statistics.PendingShipments}");
            Console.WriteLine($"Cancelled Shipments : {statistics.CancelledShipments}");

            // Deconstruct the tuple
            var (total, delivered, pending, cancelled) = statistics;

            Console.WriteLine("\n===== DECONSTRUCTED VALUES =====");
            Console.WriteLine($"Total     : {total}");
            Console.WriteLine($"Delivered : {delivered}");
            Console.WriteLine($"Pending   : {pending}");
            Console.WriteLine($"Cancelled : {cancelled}");
        }

        // Create a tracking record
        public TrackingDetails CreateTrackingDetails(
            string trackingId,
            string currentLocation,
            string deliveryStatus)
        {
            if (string.IsNullOrWhiteSpace(trackingId))
            {
                throw new ArgumentException(
                    "Tracking ID cannot be empty.", nameof(trackingId));
            }

            return new TrackingDetails(
                trackingId,
                currentLocation,
                deliveryStatus,
                DateTime.Now
            );
        }

        // Demonstrate Late Binding (Runtime Polymorphism)
        public void DemonstrateLateBinding()
        {
            Console.WriteLine("\n===== LATE BINDING DEMONSTRATION =====");

            // Base class reference holding a DomesticShipment object
            Shipment domestic = new DomesticShipment(
                "DOM101",
                "Ravi",
                "Kiran",
                "Vijayawada",
                "Hyderabad",
                5m,
                275,
                "Andhra Pradesh"
            );

            // Base class reference holding an InternationalShipment object
            Shipment international = new InternationalShipment(
                "INT101",
                "Arun",
                "Rahul",
                "India",
                "London",
                3m,
                "UK",
                500m,
                1000m
            );

            // Base class reference holding an ExpressShipment object
            Shipment express = new ExpressShipment(
                "EXP101",
                "Priya",
                "Sita",
                "Guntur",
                "Chennai",
                2m,
                450,
                "Andhra Pradesh",
                "High",
                24
            );

            // Store derived class objects in base class references
            Shipment[] shipments =
            {
                domestic,
                international,
                express
            };

            // Runtime polymorphism
            foreach (Shipment shipment in shipments)
            {
                Console.WriteLine("\n--------------------------------");

                Console.WriteLine(
                    $"Shipment Type: {shipment.GetType().Name}"
                );

                shipment.DisplayShipmentDetails();
                                Console.WriteLine(
                    $"Calculated Delivery Charge: Rs. {shipment.CalculateDeliveryCharge()}"
                );
            }

            Console.WriteLine("\nLate binding demonstration completed.");
        }
    }
}