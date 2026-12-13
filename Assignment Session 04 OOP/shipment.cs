using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_04_OOP
{
    internal abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }


        public string TrackingCode
        {
            get { return trackingCode; }

            private set
            {
                trackingCode = !string.IsNullOrWhiteSpace(value) ? value : trackingCode;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                description = !string.IsNullOrWhiteSpace(value)
                    ? value
                    : description;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                weight = value > 0 ? value : weight;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }

            private set
            {
                deliveryFee = value > 0 ? value : deliveryFee;
            }
        }

        public abstract decimal EstimatedCost { get; }              // Abstract property


        public Shipment(string trackingCode)
            : this(
                  trackingCode, "UNKNOWN", 1, 50,
                  new DeliveryAddress("main city", "main street", 1)
                  )
        {

        }

        public Shipment(
            string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

       
        public abstract void PrintShipment();                // Abstract method


        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }
    }
}
