using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_04_OOP
{
    internal class StandardShipment : Shipment ,ITrackable,IInsurable
    {
        public StandardShipment(string trackingCode) : base(trackingCode)
        {
        }

        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5); } }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
