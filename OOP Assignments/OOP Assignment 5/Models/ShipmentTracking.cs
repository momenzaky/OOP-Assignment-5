using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2.Models
{
    internal abstract partial class Shipment
    {
        public string TrackingInformation
        {
            get
            {
                return $"Tracking Code: {TrackingCode}";
            }
        }

        partial void OnShipmentCreated()
        {
            Console.WriteLine($"Shipment {TrackingCode} Created Successfully");
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }


}
