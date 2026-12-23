using System;

namespace OOP_Assignment_2.Models
{
    internal abstract partial class Shipment
    {
        private static int totalShipmentsCreated;

        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        private string trackingStatus = "In Transit";

        // Static Constructor
        static Shipment()
        {
            totalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        // Properties
        public string TrackingCode
        {
            get { return trackingCode; }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public string TrackingStatus
        {
            get { return trackingStatus; }
            set
            {
                UpdateTrackingStatus(value);
            }
        }

        public abstract decimal EstimatedCost { get; }

        // Partial Methods
        partial void OnShipmentCreated();

        partial void OnTrackingStatusChanged(string newStatus);

        // Constructors
        public Shipment(string trackingCode)
        {
            this.trackingCode = string.IsNullOrWhiteSpace(trackingCode)
                ? "Unknown" : trackingCode;

            description = "Unknown";
            weight = 1;
            deliveryFee = 50;

            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            totalShipmentsCreated++;

            OnShipmentCreated();
        }

        public Shipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Update Tracking Status
        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus) &&
                trackingStatus != newStatus)
            {
                trackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }

        // Update Delivery Fee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Method Overloading
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }

        // Abstract Method
        public abstract void PrintShipment();

        // Static Method
        public static int GetTotalShipmentsCreated()
        {
            return totalShipmentsCreated;
        }

        // Object Copying
        public Shipment CopyShipment()
        {
            return (Shipment)MemberwiseClone();
        }

        // Shallow Copy
        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        // Deep Copy
        public Shipment DeepCopy()
        {
            Shipment copiedShipment = (Shipment)MemberwiseClone();

            copiedShipment.Destination = new DeliveryAddress(
                Destination.City,
                Destination.Street,
                Destination.BuildingNumber
            );

            return copiedShipment;
        }
    }
}