using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2.Models
{
    internal class DeliveryCenter
    {
        private Shipment?[] shipments;

        private string centerName = "";

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
            }
        }

        public Driver CenterDriver { get; private set; }

        public DeliveryCenter(string centerName, Driver centerDriver)
        {
            CenterName = centerName;
            shipments = new Shipment?[20];
            CenterDriver = centerDriver;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (Shipment? shipment in shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            if (this[shipment.TrackingCode] != null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("\nPrinting Using DeliveryHelper...");

            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null)
                {
                    DeliveryHelper.PrintShipmentDetails(shipment);
                }
            }

        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("\nPrinting Tracking Statuses...");

            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null)
                {
                    Console.WriteLine(
                        $"{shipment.TrackingCode}: {shipment.TrackingStatus}");
                }
            }
        }

        public void PrintInsuranceCosts()
        {
            Console.WriteLine("\nPrinting Insurance Costs...");

            foreach (Shipment? shipment in shipments)
            {
                if (shipment is IInsurable insurable)
                {
                    Console.WriteLine(
                        $"{shipment.TrackingCode}: {insurable.CalculateInsurance()} EGP");
                }
            }
        }
    }
}

