using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2.Models
{
    internal static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine("Tracking Report");
            Console.WriteLine("----------------------------");
            Console.WriteLine(shipment.GetTrackingStatus());
            Console.WriteLine("----------------------------");
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine("Insurance Report");
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance()} EGP");
            Console.WriteLine("----------------------------");
        }
    }
}
