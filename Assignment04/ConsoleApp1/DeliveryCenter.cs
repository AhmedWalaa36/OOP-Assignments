using System;
using ConsoleApp1;

namespace oop01
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;

        public string CenterName { get; set; }

        public Driver Driver { get; set; }

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }

        public Shipment this[int position]
        {
            get
            {
                if (position >= 0 && position < shipments.Length)
                {
                    return shipments[position];
                }

                return default;
            }
            set
            {
                if (position >= 0 && position < shipments.Length)
                {
                    shipments[position] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && trackingCode == shipments[i].TrackingCode)
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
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
                if (shipments[i] != null && trackingCode == shipments[i].TrackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    ITrackable trackableShipment = shipment as ITrackable;

                    if (trackableShipment != null)
                    {
                        Console.WriteLine(trackableShipment.GetTrackingStatus());
                    }
                }
            }
        }
    }
}