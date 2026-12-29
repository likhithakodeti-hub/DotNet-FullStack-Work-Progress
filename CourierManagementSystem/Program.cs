using System;
using CourierManagement.Models;
using CourierManagement.Services;
using CourierManagement.Utilities;
using CourierManagement.Exceptions;
using CourierManagement.Interfaces;

namespace CourierManagement
{
    internal class Program
    {
        // Next shipment number: SH1001, SH1002, ...
        private static int nextShipmentNumber = 1001;

        static void Main(string[] args)
        {
            // Needed so that cm³ displays correctly
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ShipmentService shipmentService = new ShipmentService();
            DeliveryService deliveryService = new DeliveryService();

            int choice;

            do
            {
                Console.WriteLine("\n======================================");
                Console.WriteLine("     COURIER AND LOGISTICS SYSTEM");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Register Customer");
                Console.WriteLine("2. Book Domestic Shipment");
                Console.WriteLine("3. Book International Shipment");
                Console.WriteLine("4. Book Express Shipment");
                Console.WriteLine("5. Display All Shipments");
                Console.WriteLine("6. Track Shipment");
                Console.WriteLine("7. Calculate Delivery Charges");
                Console.WriteLine("8. Calculate Package Dimensions");
                Console.WriteLine("9. Update Delivery Status");
                Console.WriteLine("10. Cancel Shipment");
                Console.WriteLine("11. Display Shipment Statistics");
                Console.WriteLine("12. Exit");
                Console.WriteLine("======================================");

                choice = InputHelper.ReadInt("Enter your choice: ");

                switch (choice)
                {
                    // 1. Register Customer
                    case 1:
                    {
                        Console.WriteLine("\n===== CUSTOMER REGISTRATION =====");

                        int customerId;

                        while (true)
                        {
                            customerId = InputHelper.ReadPositiveInt(
                                "Enter Customer ID: ");

                            if (!shipmentService.CustomerIdExists(customerId))
                                break;

                            Console.WriteLine(
                                "Customer ID already exists. Enter another ID.");
                        }

                        string customerName = InputHelper.ReadName(
                            "Enter Customer Name: ");

                        string email = InputHelper.ReadEmail(
                            "Enter Email: ");

                        string phoneNumber = InputHelper.ReadPhoneNumber(
                            "Enter Phone Number: ");

                        string address = InputHelper.ReadAddress(
                            "Enter Address: ");

                        Customer customer = new Customer(
                            customerId,
                            customerName,
                            email,
                            phoneNumber,
                            address);

                        shipmentService.RegisterCustomer(customer);
                        break;
                    }

                    // 2. Book Domestic Shipment
                    case 2:
                    {
                        Console.WriteLine("\n===== DOMESTIC SHIPMENT BOOKING =====");

                        try
                        {
                            string senderName = InputHelper.ReadName(
                                "Enter Sender Name: ");

                            string receiverName = InputHelper.ReadName(
                                "Enter Receiver Name: ");

                            string source = InputHelper.ReadName(
                                "Enter Source City: ");

                            string destination = InputHelper.ReadName(
                                "Enter Destination City: ");

                            decimal weight = ReadWeight(
                                "Enter Package Weight (kg): ");

                            double distance = ReadDistance(
                                "Enter Distance (km): ");

                            string state = InputHelper.ReadName(
                                "Enter State: ");

                            string shipmentId = "SH" + nextShipmentNumber;

                            DomesticShipment domesticShipment =
                                new DomesticShipment(
                                    shipmentId,
                                    senderName,
                                    receiverName,
                                    source,
                                    destination,
                                    weight,
                                    distance,
                                    state);

                            PackageDimensions dimensions =
                                ReadPackageDimensions();

                            domesticShipment.SetPackageDimensions(dimensions);

                            shipmentService.AddShipment(domesticShipment);

                            // Use up the number only after a successful booking
                            nextShipmentNumber++;

                            decimal deliveryCharge =
                                domesticShipment.CalculateDeliveryCharge();

                            decimal insurance = weight * 10m;

                            var (subtotal, gst, total) =
                                shipmentService.CalculateShipmentBill(
                                    deliveryCharge,
                                    insurance,
                                    0m);

                            PrintBooking(domesticShipment, "Domestic", subtotal, gst, total,
                                ("Base Delivery Charge", deliveryCharge),
                                ("Insurance Charge", insurance));
                        }
                        catch (InvalidWeightException ex)
                        {
                            Console.WriteLine($"Weight Error: {ex.Message}");
                        }
                        catch (InvalidDestinationException ex)
                        {
                            Console.WriteLine($"Destination Error: {ex.Message}");
                        }
                        catch (DeliveryLimitExceededException ex)
                        {
                            Console.WriteLine($"Booking Error: {ex.Message}");
                        }

                        break;
                    }

                    // 3. Book International Shipment
                    case 3:
                    {
                        Console.WriteLine(
                            "\n===== INTERNATIONAL SHIPMENT BOOKING =====");

                        try
                        {
                            string senderName = InputHelper.ReadName(
                                "Enter Sender Name: ");

                            string receiverName = InputHelper.ReadName(
                                "Enter Receiver Name: ");

                            string source = InputHelper.ReadName(
                                "Enter Source City: ");

                            string destination = InputHelper.ReadName(
                                "Enter Destination City: ");

                            decimal weight = ReadWeight(
                                "Enter Package Weight (kg): ");

                            string destinationCountry = InputHelper.ReadName(
                                "Enter Destination Country: ");

                            decimal customsCharge = ReadNonNegativeDecimal(
                                "Enter Customs Charge: ");

                            decimal internationalShippingCharge =
                                ReadNonNegativeDecimal(
                                    "Enter International Shipping Charge: ");

                            string shipmentId = "SH" + nextShipmentNumber;

                            InternationalShipment internationalShipment =
                                new InternationalShipment(
                                    shipmentId,
                                    senderName,
                                    receiverName,
                                    source,
                                    destination,
                                    weight,
                                    destinationCountry,
                                    customsCharge,
                                    internationalShippingCharge);

                            PackageDimensions dimensions =
                                ReadPackageDimensions();

                            internationalShipment.SetPackageDimensions(
                                dimensions);

                            shipmentService.AddShipment(
                                internationalShipment);

                            // Use up the number only after a successful booking
                            nextShipmentNumber++;

                            decimal deliveryCharge =
                                internationalShipment.CalculateDeliveryCharge();

                            // Access the object through an interface reference
                            IInsurable insurable = internationalShipment;

                            decimal insurance =
                                insurable.CalculateInsurance();

                            // Remove customs from deliveryCharge here because
                            // customs is added separately in the bill.
                            decimal shippingAndDelivery =
                                deliveryCharge - customsCharge +
                                internationalShippingCharge;

                            var (subtotal, gst, total) =
                                shipmentService.CalculateShipmentBill(
                                    shippingAndDelivery,
                                    insurance,
                                    customsCharge);

                            insurable.DisplayInsuranceDetails();
                            PrintBooking(internationalShipment, "International", subtotal, gst, total,
                                ("Base Delivery Charge", deliveryCharge - customsCharge),
                                ("Shipping Charge", internationalShippingCharge),
                                ("Customs Charge", customsCharge),
                                ("Insurance Charge", insurance));
                        }
                        catch (InvalidWeightException ex)
                        {
                            Console.WriteLine($"Weight Error: {ex.Message}");
                        }
                        catch (InvalidDestinationException ex)
                        {
                            Console.WriteLine($"Destination Error: {ex.Message}");
                        }
                        catch (DeliveryLimitExceededException ex)
                        {
                            Console.WriteLine($"Booking Error: {ex.Message}");
                        }

                        break;
                    }

                    // 4. Book Express Shipment
                    case 4:
                    {
                        Console.WriteLine("\n===== EXPRESS SHIPMENT BOOKING =====");

                        try
                        {
                            string senderName = InputHelper.ReadName(
                                "Enter Sender Name: ");

                            string receiverName = InputHelper.ReadName(
                                "Enter Receiver Name: ");

                            string source = InputHelper.ReadName(
                                "Enter Source City: ");

                            string destination = InputHelper.ReadName(
                                "Enter Destination City: ");

                            decimal weight = ReadWeight(
                                "Enter Package Weight (kg): ");

                            double distance = ReadDistance(
                                "Enter Distance (km): ");

                            string state = InputHelper.ReadName(
                                "Enter State: ");

                            string priorityLevel;

                            while (true)
                            {
                                priorityLevel = InputHelper.ReadString(
                                    "Enter Priority Level (High/Medium): ");

                                if (priorityLevel.Equals(
                                        "High",
                                        StringComparison.OrdinalIgnoreCase) ||
                                    priorityLevel.Equals(
                                        "Medium",
                                        StringComparison.OrdinalIgnoreCase))
                                {
                                    priorityLevel =
                                        char.ToUpper(priorityLevel[0]) +
                                        priorityLevel.Substring(1).ToLower();

                                    break;
                                }

                                Console.WriteLine(
                                    "Enter only High or Medium.");
                            }

                            int expectedDeliveryHours;

                            while (true)
                            {
                                expectedDeliveryHours =
                                    InputHelper.ReadPositiveInt(
                                        "Enter Expected Delivery Hours: ");

                                if (expectedDeliveryHours <= 72)
                                    break;

                                Console.WriteLine(
                                    "Expected delivery hours cannot exceed 72.");
                            }

                            string shipmentId = "SH" + nextShipmentNumber;

                            ExpressShipment expressShipment =
                                new ExpressShipment(
                                    shipmentId,
                                    senderName,
                                    receiverName,
                                    source,
                                    destination,
                                    weight,
                                    distance,
                                    state,
                                    priorityLevel,
                                    expectedDeliveryHours);

                            PackageDimensions dimensions =
                                ReadPackageDimensions();

                            expressShipment.SetPackageDimensions(dimensions);

                            shipmentService.AddShipment(expressShipment);

                            // Use up the number only after a successful booking
                            nextShipmentNumber++;

                            decimal deliveryCharge =
                                expressShipment.CalculateDeliveryCharge();

                            decimal insurance = weight * 10m;

                            var (subtotal, gst, total) =
                                shipmentService.CalculateShipmentBill(
                                    deliveryCharge,
                                    insurance,
                                    0m);

                            PrintBooking(expressShipment, "Express", subtotal, gst, total,
                                ("Base Delivery Charge", deliveryCharge - 200m),
                                ("Express Charge", 200m),
                                ("Insurance Charge", insurance));
                        }
                        catch (InvalidWeightException ex)
                        {
                            Console.WriteLine($"Weight Error: {ex.Message}");
                        }
                        catch (InvalidDestinationException ex)
                        {
                            Console.WriteLine($"Destination Error: {ex.Message}");
                        }
                        catch (DeliveryLimitExceededException ex)
                        {
                            Console.WriteLine($"Booking Error: {ex.Message}");
                        }

                        break;
                    }

                    // 5. Display All Shipments
                    case 5:
                    {
                        Console.WriteLine("\n===== ALL SHIPMENTS =====");

                        // Late binding occurs through Shipment references
                        // inside ShipmentService.DisplayAllShipments().
                        shipmentService.DisplayAllShipments();

                        break;
                    }

                    // 6. Track Shipment
                    case 6:
                    {
                        Console.WriteLine("\n===== TRACK SHIPMENT =====");

                        try
                        {
                            string shipmentId = InputHelper.ReadString(
                                "Enter Shipment ID: ");

                            Shipment shipment =
                                shipmentService.FindShipment(shipmentId);

                            shipmentService.DisplayTrackingDetails(shipmentId);

                            // Interface reference
                            if (shipment is ITrackable trackable)
                            {
                                Console.WriteLine(
                                    "\n===== INTERFACE-BASED TRACKING =====");

                                deliveryService.TrackShipment(trackable);
                            }
                            else
                            {
                                Console.WriteLine(
                                    "Tracking is not available for this shipment.");
                            }
                        }
                        catch (ShipmentNotFoundException ex)
                        {
                            Console.WriteLine($"Tracking Error: {ex.Message}");
                        }

                        break;
                    }

                    // 7. Calculate Delivery Charges
                    case 7:
                    {
                        Console.WriteLine(
                            "\n===== CALCULATE DELIVERY CHARGES =====");

                        Console.WriteLine("1. Calculate Charge by Weight");
                        Console.WriteLine(
                            "2. Calculate Charge by Weight and Distance");
                        Console.WriteLine(
                            "3. Calculate Charge with Insurance");
                        Console.WriteLine(
                            "4. Calculate Charge for Existing Shipment");

                        int chargeChoice = InputHelper.ReadInt(
                            "Enter your choice: ");

                        switch (chargeChoice)
                        {
                            case 1:
                            {
                                double weight = (double)ReadWeight(
                                    "Enter Weight (kg): ");

                                decimal charge =
                                    shipmentService.CalculateCharge(weight);

                                Console.WriteLine(
                                    $"Delivery Charge: Rs. {charge}");

                                break;
                            }

                            case 2:
                            {
                                double weight = (double)ReadWeight(
                                    "Enter Weight (kg): ");

                                double distance = ReadDistance(
                                    "Enter Distance (km): ");

                                decimal charge =
                                    shipmentService.CalculateCharge(
                                        weight,
                                        distance);

                                Console.WriteLine(
                                    $"Delivery Charge: Rs. {charge}");

                                break;
                            }

                            case 3:
                            {
                                double weight = (double)ReadWeight(
                                    "Enter Weight (kg): ");

                                double distance = ReadDistance(
                                    "Enter Distance (km): ");

                                decimal insurance = ReadNonNegativeDecimal(
                                    "Enter Insurance Charge: ");

                                decimal charge =
                                    shipmentService.CalculateCharge(
                                        weight,
                                        distance,
                                        insurance);

                                Console.WriteLine(
                                    $"Total Delivery Charge: Rs. {charge}");

                                break;
                            }

                            case 4:
                            {
                                try
                                {
                                    string shipmentId =
                                        InputHelper.ReadString(
                                            "Enter Shipment ID: ");

                                    Shipment shipment =
                                        shipmentService.FindShipment(
                                            shipmentId);

                                    decimal actualCharge =
                                        shipment.CalculateDeliveryCharge();

                                    Console.WriteLine(
                                        "\n===== SHIPMENT CHARGE DETAILS =====");

                                    Console.WriteLine(
                                        $"Shipment ID     : {shipment.ShipmentId}");

                                    Console.WriteLine(
                                        $"Shipment Type   : {shipment.GetType().Name}");

                                    Console.WriteLine(
                                        $"Delivery Charge : Rs. {actualCharge}");
                                }
                                catch (ShipmentNotFoundException ex)
                                {
                                    Console.WriteLine($"Error: {ex.Message}");
                                }

                                break;
                            }

                            default:
                                Console.WriteLine(
                                    "Invalid choice. Select 1 to 4.");
                                break;
                        }

                        break;
                    }

                    // 8. Calculate Package Dimensions
                    case 8:
                    {
                        Console.WriteLine(
                            "\n===== CALCULATE PACKAGE DIMENSIONS =====");

                        double length = ReadPositiveDouble(
                            "Enter Length (cm): ");

                        double width = ReadPositiveDouble(
                            "Enter Width (cm): ");

                        double height = ReadPositiveDouble(
                            "Enter Height (cm): ");

                        PackageDimensions package =
                            new PackageDimensions(length, width, height);

                        IMeasurable measurable = package;

                        measurable.DisplayDimensions();

                        Console.WriteLine(
                            "\n===== VALUE TYPE DEMONSTRATION =====");

                        PackageDimensions copiedPackage = package;

                        copiedPackage.Length += 10;

                        Console.WriteLine(
                            $"Original Package Length : {package.Length} cm");

                        Console.WriteLine(
                            $"Copied Package Length   : {copiedPackage.Length} cm");

                        Console.WriteLine(
                            "Changing the copied struct does not affect the original.");

                        break;
                    }

                    // 9. Update Delivery Status
                    case 9:
                    {
                        Console.WriteLine(
                            "\n===== UPDATE DELIVERY STATUS =====");

                        try
                        {
                            string shipmentId = InputHelper.ReadString(
                                "Enter Shipment ID: ");

                            Shipment shipment =
                                shipmentService.FindShipment(shipmentId);

                            // Finished shipments cannot be changed
                            if (shipment.DeliveryStatus is "Cancelled" or "Delivered")
                            {
                                Console.WriteLine(
                                    $"Shipment is already {shipment.DeliveryStatus}. " +
                                    "Its status cannot be changed.");
                                break;
                            }

                            Console.WriteLine("\nAvailable Delivery Status:");
                            Console.WriteLine("1. Booked");
                            Console.WriteLine("2. In Transit");
                            Console.WriteLine("3. Out for Delivery");
                            Console.WriteLine("4. Delivered");

                            int statusChoice = InputHelper.ReadInt(
                                "Select New Status: ");

                            string newStatus = statusChoice switch
                            {
                                1 => "Booked",
                                2 => "In Transit",
                                3 => "Out for Delivery",
                                4 => "Delivered",
                                _ => ""
                            };

                            if (string.IsNullOrEmpty(newStatus))
                            {
                                Console.WriteLine(
                                    "Invalid status choice.");

                                break;
                            }

                            // Demonstrate interface-based status update
                            if (shipment is IDeliverable deliverable)
                            {
                                if (newStatus == "In Transit")
                                    deliveryService.UpdateShipmentStatus(deliverable);
                                else if (newStatus == "Delivered")
                                    deliveryService.DeliverShipment(deliverable);
                            }

                            // Update the shipment and its tracking record
                            shipmentService.UpdateShipmentStatus(
                                shipmentId,
                                newStatus);
                        }
                        catch (ShipmentNotFoundException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }

                        break;
                    }

                    // 10. Cancel Shipment
                    case 10:
                    {
                        Console.WriteLine("\n===== CANCEL SHIPMENT =====");

                        try
                        {
                            string shipmentId = InputHelper.ReadString(
                                "Enter Shipment ID: ");

                            // CancelShipment itself displays the result.
                            shipmentService.CancelShipment(shipmentId);
                        }
                        catch (ShipmentNotFoundException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }

                        break;
                    }

                    // 11. Display Shipment Statistics
                    case 11:
                    {
                        Console.WriteLine(
                            "\n===== SHIPMENT STATISTICS =====");

                        var statistics =
                            shipmentService.GetShipmentStatistics();

                        Console.WriteLine("----------------------------------");
                        Console.WriteLine(
                            $"Total Shipments     : {statistics.TotalShipments}");

                        Console.WriteLine(
                            $"Delivered Shipments : {statistics.DeliveredShipments}");

                        Console.WriteLine(
                            $"Pending Shipments   : {statistics.PendingShipments}");

                        Console.WriteLine(
                            $"Cancelled Shipments : {statistics.CancelledShipments}");

                        Console.WriteLine("----------------------------------");

                        // Tuple deconstruction
                        var (total, delivered, pending, cancelled) =
                            statistics;

                        Console.WriteLine("\n===== DECONSTRUCTED VALUES =====");
                        Console.WriteLine($"Total     : {total}");
                        Console.WriteLine($"Delivered : {delivered}");
                        Console.WriteLine($"Pending   : {pending}");
                        Console.WriteLine($"Cancelled : {cancelled}");

                        break;
                    }

                    // 12. Exit
                    case 12:
                    {
                        RunConceptDemonstrations(
                            deliveryService,
                            shipmentService);

                        Console.WriteLine(
                            "Thank you for using Courier Management System!");

                        break;
                    }

                    default:
                    {
                        Console.WriteLine(
                            "Invalid choice. Please select 1 to 12.");

                        break;
                    }
                }

            } while (choice != 12);
        }

        // Run all required concept demonstrations
        private static void RunConceptDemonstrations(
            DeliveryService deliveryService,
            ShipmentService shipmentService)
        {
            Console.WriteLine(
                "\n===== C# CONCEPT DEMONSTRATIONS =====");

            deliveryService.DemonstrateCustomerRecords();

            deliveryService.DemonstratePackageDimensions();

            deliveryService.DemonstrateBilling(shipmentService);

            deliveryService.DemonstrateShipmentStatistics(
                shipmentService);

            deliveryService.DemonstrateDynamicTypes();

            deliveryService.DemonstrateBuiltInExceptions();

            deliveryService.DemonstrateLateBinding();

            Console.WriteLine(
                "\nAll concept demonstrations completed.");
        }

        // Print booking details followed by the invoice
        private static void PrintBooking(
            Shipment shipment,
            string shipmentType,
            decimal subtotal,
            decimal gst,
            decimal total,
            params (string Name, decimal Amount)[] charges)
        {
            const string line = "========================================";

            Console.WriteLine($"\n{line}");
            Console.WriteLine("        SHIPMENT BOOKING DETAILS");
            Console.WriteLine($"{line}\n");
            Console.WriteLine($"Shipment ID       : {shipment.ShipmentId}");
            Console.WriteLine($"Sender Name       : {shipment.SenderName}");
            Console.WriteLine($"Receiver Name     : {shipment.ReceiverName}");
            Console.WriteLine($"Shipment Type     : {shipmentType}");
            Console.WriteLine($"Source            : {shipment.Source}");
            Console.WriteLine($"Destination       : {shipment.Destination}");
            Console.WriteLine($"Package Weight    : {shipment.Weight} kg");
            Console.WriteLine($"Delivery Status   : {shipment.DeliveryStatus}");

            Console.WriteLine($"\n{line}");
            Console.WriteLine("            SHIPMENT INVOICE");
            Console.WriteLine($"{line}\n");

            foreach (var charge in charges)
            {
                Console.WriteLine($"{charge.Name,-20} : Rs. {charge.Amount:0.##}");
            }

            Console.WriteLine($"{"Subtotal",-20} : Rs. {subtotal:0.##}");
                        Console.WriteLine($"{"GST (18%)",-20} : Rs. {gst:0.##}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"{"Final Amount",-20} : Rs. {total:0.##}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("\nShipment Booked Successfully!");
        }

        // Read package dimensions
        private static PackageDimensions ReadPackageDimensions()
        {
            Console.WriteLine("\n===== PACKAGE DIMENSIONS =====");

            double length = ReadPositiveDouble(
                "Enter Length (cm): ");

            double width = ReadPositiveDouble(
                "Enter Width (cm): ");

            double height = ReadPositiveDouble(
                "Enter Height (cm): ");

            return new PackageDimensions(
                length,
                width,
                height);
        }

        // Read a positive double value
        private static double ReadPositiveDouble(string message)
        {
            while (true)
            {
                double value = InputHelper.ReadDouble(message);

                if (double.IsFinite(value) && value > 0)
                    return value;

                Console.WriteLine(
                    "Enter a valid number greater than zero.");
            }
        }

        // Read package weight (greater than 0 and up to 50 kg)
        private static decimal ReadWeight(string message)
        {
            while (true)
            {
                decimal value = InputHelper.ReadDecimal(message);

                try
                {
                    if (value <= 0 || value > 50)
                    {
                        throw new InvalidWeightException(
                            "Package weight must be greater than 0 and not exceed 50 kg.");
                    }

                    return value;
                }
                catch (InvalidWeightException ex)
                {
                    Console.WriteLine("Exception: InvalidWeightException");
                    Console.WriteLine($"Message: {ex.Message}");
                    Console.WriteLine("Please enter a valid package weight.");
                }
            }
        }

        // Read distance with an upper limit to prevent overflow
        private static double ReadDistance(string message)
        {
            while (true)
            {
                double value = ReadPositiveDouble(message);

                if (value <= 100000)
                    return value;

                Console.WriteLine("Distance cannot exceed 100000 km.");
            }
        }

        // Read a non-negative decimal value
        private static decimal ReadNonNegativeDecimal(string message)
        {
            while (true)
            {
                decimal value = InputHelper.ReadDecimal(message);

                if (value >= 0 && value <= 1000000)
                    return value;

                Console.WriteLine(
                    "Enter an amount from 0 to 1000000.");
            }
        }
    }
}