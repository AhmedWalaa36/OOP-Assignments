using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop01
{
    internal class Shipment
    {
        private string trackingCode;
        private string description;
        private float weight;
        private float deliveryfee;
        public DeliveryAddress Destination { get; set; }

        public string TrackingCode 
        {
            get { return trackingCode; }

            set 
            {
                if (!(string.IsNullOrWhiteSpace(value)))
                {
                    trackingCode = value;
                }
            }
        }
        public string Description
        {
            get { return description; }

            set
            {
                if (!(string.IsNullOrWhiteSpace(value)))
                {
                    description = value;
                }
            }
        }
        public float Weight
        {
            get { return weight; }

            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }
        public float Deliveryfee
        {
            get { return deliveryfee; }

           private set
            {
                if (value > 0)
                {
                    deliveryfee = value;
                }
            }
        }
        public virtual float EstimatedCost
        {
            get { return deliveryfee + (weight * 5); }
        }

        
        public Shipment(string trackingCode, string description, float weight, float deliveryfee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            Deliveryfee = deliveryfee;
            Destination = destination;
        }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("unknown", "unknown", 0)){ }
        

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0) { deliveryfee = (float)newFee;}
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine("================================");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"weight : {Weight}");
            Console.WriteLine($"deliveryfee : {Deliveryfee}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost}");
            Console.WriteLine($"destination : {Destination.GetFullAddress()}");
            Console.WriteLine("================================");

        }
        public void UpdateWeight(float newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }
        public void UpdateWeight(float newWeight, float extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
            {
                Weight = newWeight + extraPackingWeight;
            }
        }


    }   
}
