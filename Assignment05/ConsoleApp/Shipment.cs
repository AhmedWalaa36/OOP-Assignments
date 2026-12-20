using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal partial  class Shipment
    {
        public static int TotalShipmentsCreated;
        protected string _trackingCode;
        protected string _description;
        protected decimal _weight;
        protected decimal _deliveryFee;

        static Shipment() {
            TotalShipmentsCreated = 0;
            Console.WriteLine("from static constructor");
        }
        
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
            TotalShipmentsCreated++;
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
        public virtual decimal EstimatedCost { get; }
        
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

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {_trackingCode}");
            Console.WriteLine($"Description: {_description}");
            Console.WriteLine($"Weight: {_weight}");
            Console.WriteLine($"Delivery Fee: {_deliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
        }

        //public abstract Shipment CopyShipment();

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();//this return object we must use casting
        }

        public Shipment DeepCopy()
        {
            DeliveryAddress newDeliveryAddress = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            Shipment copy = new StandardShipment(TrackingCode,Description,Weight,DeliveryFee,newDeliveryAddress);
            return copy;
        }
            
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public partial void OnTrackingStatusChanged(string newStatus)
        {
            Status = newStatus;
            Console.WriteLine("tracking status changed to: " + newStatus);
        }



    }

    
}
