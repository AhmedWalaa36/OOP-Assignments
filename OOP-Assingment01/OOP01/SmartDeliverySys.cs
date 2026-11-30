using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OOP01
{
    public struct DeliveryAddress
    {
        private string city;
        private string street;
        private int buildingNumber;

        public string City
        {
            get { return city; }
            private set { city = value; }
        }

        public string Street
        {
            get { return street; }
            private set { street = value; }
        }

        public int BuildingNumber
        {
            get { return buildingNumber; }
            private set { buildingNumber = value; }
        }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return City + " " + Street + " " + BuildingNumber;
        }

        public void ChangeAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
    }
    public struct Shipment
    {
        private string trackingCode;
        private string description;
        private float weight;
        private float deliveryFee;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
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

        public float Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public float DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public float EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        
        public Shipment(string trackingCode)
        {
            this.trackingCode = "";
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            TrackingCode = trackingCode;
        }

       
        public Shipment(string trackingCode,string description,float weight,float deliveryFee,DeliveryAddress destination)
        {
            this.trackingCode = "";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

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
                DeliveryFee = (float)newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine("---------------------------");
        }
    }
    public struct DeliveryCenter
    {
        private Shipment[] shipments;

        public DeliveryCenter(int size = 10)
        {
            shipments = new Shipment[size];
        }

       
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }

                return default;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

       
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode &&
                        !string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }

       
        public bool AddShipment(Shipment shipment)
        {
            if (string.IsNullOrWhiteSpace(shipment.TrackingCode))
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
    }
}
