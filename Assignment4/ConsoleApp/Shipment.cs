using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal abstract class Shipment
    {
        protected string _trackingCode;
        protected string _description;
        protected decimal _weight;
        protected decimal _deliveryFee;

        public Shipment(string trackingCode)
        {
            _trackingCode = trackingCode;
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
             Destination = default;
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            :this(trackingCode)
        {
            _trackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

        }
        public DeliveryAddress Destination {get; set;}
        public string TrackingCode
        {
            get
            {
                return _trackingCode;
            }
            
        }
        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }
        public decimal Weight
        {
            get
            {
                return _weight;
            }
            set
            {
                if (value > 0 )
                {
                    _weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get
            {
                return _deliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }
        public abstract decimal EstimatedCost { get; }
        public string Status { get; set; }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
            else
            {
                Console.WriteLine("Please Enter Correct Delivery Fee");
            }
        }
        public void UpdateShipmentWeight(decimal weight)
        {
            if (weight > 0)
            {
                Weight = weight;
            }
            else
            {
                Console.WriteLine("Please Enter Correct Weight");
            }
        }
        public void UpdateShipmentWeight(decimal weight , decimal extraPackingWeight)
        {
            if (weight > 0 && extraPackingWeight > 0)
            {
                Weight = weight + extraPackingWeight;
            }
            else
            {
                Console.WriteLine("Please Enter Correct Weight");
            }
        }
        public abstract void PrintShipment();
        
    }

    
}
