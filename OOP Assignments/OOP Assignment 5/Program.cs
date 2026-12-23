using OOP_Assignment_2.Models;
using OOP_Assignment_2.Models.OOP_Assignment_2.Models;


namespace OOP_Assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
          


            #region Standard Shipment
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine() ?? "Unknown";

            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
            DeliveryCenter center = new DeliveryCenter(centerName, driver);

            Console.WriteLine("\nDelivery Center Created Successfully!");

            Console.WriteLine("\n--- Standard Shipment ---");

            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string description = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal weight = decimal.Parse(Console.ReadLine() ?? "1");

            Console.Write("Delivery Fee: ");
            decimal deliveryFee = decimal.Parse(Console.ReadLine() ?? "50");

            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string street = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int buildingNumber = int.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);

            StandardShipment standard = new StandardShipment(
                trackingCode, description, weight, deliveryFee, address);

            center.AddShipment(standard);

            Console.WriteLine("\nStandard Shipment Added Successfully!");
            #endregion


            #region Express Shipment

            Console.WriteLine("\n--- Express Shipment ---");

            Console.Write("Tracking Code: ");
            string expressCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine() ?? "1");

            Console.Write("Delivery Fee: ");
            decimal expressDeliveryFee = decimal.Parse(Console.ReadLine() ?? "50");

            Console.Write("City: ");
            string expressCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int expressBuilding = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress expressAddress =
                new DeliveryAddress(expressCity, expressStreet, expressBuilding);

            ExpressShipment express = new ExpressShipment(
                expressCode,
                expressDescription,
                expressWeight,
                expressDeliveryFee,
                expressAddress,
                extraFee);

            center.AddShipment(express);

            Console.WriteLine("\nExpress Shipment Added Successfully!");
            #endregion

            #region International Shipment

            Console.WriteLine("\n--- International Shipment ---");

            Console.Write("Tracking Code: ");
            string internationalCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine() ?? "1");

            Console.Write("Delivery Fee: ");
            decimal internationalDeliveryFee = decimal.Parse(Console.ReadLine() ?? "50");

            Console.Write("City: ");
            string internationalCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int internationalBuilding = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? "";

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress internationalAddress =
                new DeliveryAddress(internationalCity, internationalStreet, internationalBuilding);

            InternationalShipment international = new InternationalShipment(
                internationalCode,
                internationalDescription,
                internationalWeight,
                internationalDeliveryFee,
                internationalAddress,
                country,
                customsFee);

            center.AddShipment(international);

            Console.WriteLine("\nInternational Shipment Added Successfully!");

            #endregion

            #region Priority International Shipment

            Console.WriteLine("\n--- Priority International Shipment ---");

            DeliveryAddress priorityAddress =
                new DeliveryAddress("Cairo", "Nasr City", 10);

            PriorityInternationalShipment priority =
                new PriorityInternationalShipment(
                    "PR-001",
                    "Urgent Package",
                    3m,
                    100m,
                    priorityAddress,
                    "UAE",
                    50m);

            center.AddShipment(priority);

            Console.WriteLine("\nPriority International Shipment Added Successfully!");

            Console.WriteLine("\n========== PRIORITY CUSTOMS REPORT ==========");
            priority.GenerateCustomsReport();

            #endregion


            #region Completed Shipment

            Console.WriteLine("\n--- Completed Shipment ---");

            DeliveryAddress completedAddress =
                new DeliveryAddress("Cairo", "Maadi", 15);

            CompletedShipment completed = new CompletedShipment(
                "CM-001",
                "Completed Package",
                2m,
                50m,
                completedAddress);

            center.AddShipment(completed);

            Console.WriteLine("\nCompleted Shipment Added Successfully!");

            #endregion


            #region Static Members and Delivery Utilities

            Console.WriteLine("\n========== SYSTEM INFORMATION ==========");

            Console.WriteLine("Total Shipments Created: " +
                Shipment.GetTotalShipmentsCreated());

            DeliveryUtilities.PrintSystemTime();

            DeliveryUtilities.PrintSeparator();

            #endregion


            #region Shipment Extension Methods

            Console.WriteLine("\n========== SHIPMENT SUMMARIES ==========");

            Shipment[] allShipments = {  standard,  express,  international, priority,  completed };


            foreach (Shipment shipment in allShipments)
            {
                Console.WriteLine(shipment.GetSummary());
            }

            // Check Delivery Status
            Console.WriteLine("\n========== DELIVERY CHECK ==========");

            foreach (Shipment shipment in allShipments)
            {
                Console.WriteLine(
                    $"{shipment.TrackingCode}: Is Delivered? {shipment.IsDelivered()}");
            }

            #endregion

            #region Object Copying

            Console.WriteLine("\n========== OBJECT COPYING ==========");

            Shipment original = standard;

            Shipment assignedCopy = original;

            Shipment shallowCopy = original.ShallowCopy();

            Shipment deepCopy = original.DeepCopy();

            Console.WriteLine("\nOriginal Destination: " + original.Destination.City);
            Console.WriteLine("Assigned Copy Destination: " + assignedCopy.Destination.City);
            Console.WriteLine("Shallow Copy Destination: " + shallowCopy.Destination.City);
            Console.WriteLine("Deep Copy Destination: " + deepCopy.Destination.City);

            original.Destination.City = "Alexandria";

            Console.WriteLine("\nAfter Changing Original Destination:");

            Console.WriteLine("Original: " + original.Destination.City);
            Console.WriteLine("Assignment Copy: " + assignedCopy.Destination.City);
            Console.WriteLine("Shallow Copy: " + shallowCopy.Destination.City);
            Console.WriteLine("Deep Copy: " + deepCopy.Destination.City);

            #endregion


            #region Tracking Status Update

            Console.WriteLine("\n========== TRACKING STATUS UPDATE ==========");

            standard.TrackingStatus = "Delivered";
            express.TrackingStatus = "Out for Delivery";
            international.TrackingStatus = "Customs Clearance";

            Console.WriteLine("\nUpdated Tracking Statuses:");

            center.PrintTrackingStatuses();

            Console.WriteLine("\n========== UPDATED DELIVERY CHECK ==========");

            foreach (Shipment shipment in allShipments)
            {
                Console.WriteLine(
                    $"{shipment.TrackingCode}: Is Delivered? {shipment.IsDelivered()}");
            }

            #endregion

            #region Method Overloading

            Console.WriteLine("\n========== METHOD OVERLOADING ==========");

            // First overloaded method
            standard.UpdateWeight(5m);

            // Second overloaded method
            express.UpdateWeight(5m, 2m);

            Console.WriteLine("Standard Weight: " + standard.Weight);
            Console.WriteLine("Express Weight: " + express.Weight);

            #endregion


            #region All Shipment

            Console.WriteLine("\n========== ALL SHIPMENTS ==========");
            center.PrintAllShipments();
            #endregion

            #region Tracking Statuses

            Console.WriteLine("\n========== TRACKING STATUSES ==========");

            center.PrintTrackingStatuses();

            #endregion

            #region Insurance Costs

            Console.WriteLine("\n========== INSURANCE COSTS ==========");

            center.PrintInsuranceCosts();

            #endregion


            #region Delivery Report

            Console.WriteLine("\n========== DELIVERY REPORT ==========");

            DeliveryReport.PrintShipment(standard);
            DeliveryReport.PrintInsurance(standard);

            DeliveryReport.PrintShipment(express);
            DeliveryReport.PrintInsurance(express);

            DeliveryReport.PrintShipment(international);
            DeliveryReport.PrintInsurance(international);

            #endregion

            #region ITrackable Array

            Console.WriteLine("\n========== ITRACKABLE ARRAY ==========");

            ITrackable[] trackableShipments ={ standard,express, international,priority};

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            #endregion

            #region IInsurable Array

            Console.WriteLine("\n========== IINSURABLE ARRAY ==========");

            IInsurable[] insurableShipments ={standard,express,international,priority};

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine("Insurance Cost: " +
                    shipment.CalculateInsurance() + " EGP");
            }

            #endregion

            #region  SEARCH SHIPMENT

            Console.WriteLine("\n========== SEARCH SHIPMENT ==========");

            Console.Write("Enter Tracking Code to search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found!");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("\nShipment Not Found!");
            }
            #endregion

            #region Integer Indexer

            Console.WriteLine("\n========== INTEGER INDEXER ==========");

            Shipment? firstShipment = center[0];

            if (firstShipment != null)
            {
                Console.WriteLine("First Shipment:");
                firstShipment.PrintShipment();
            }

            #endregion

            #region Polymorphism Array

            Console.WriteLine("\n========== POLYMORPHISM ARRAY ==========");

            Shipment[] shipmentArray =
            { standard,express,international, priority, completed };

            foreach (Shipment shipment in shipmentArray)
            {
                shipment.PrintShipment();
            }

            #endregion

            #region REMOVE SHIPMENT

            Console.WriteLine("\n========== REMOVE SHIPMENT ==========");

            Console.Write("Enter Tracking Code to remove: ");
            string removeCode = Console.ReadLine() ?? "";

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
            {
                Console.WriteLine("\nShipment Removed Successfully!");
            }
            else
            {
                Console.WriteLine("\nShipment Not Found!");
            }

            Console.WriteLine("\n========== REMAINING SHIPMENTS ==========");
            center.PrintAllShipments();

            #endregion


        }

       
    }
}
