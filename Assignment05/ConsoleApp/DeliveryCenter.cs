using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class DeliveryCenter
    {
        Shipment []shipments = new Shipment [20];
        private string _centerName;
        public Driver Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            _centerName = centerName;
        }
        public Shipment this[int index]
        {
            get 
            {
                if (index < 0 || index >= shipments.Length)
                    return default;
                else
                    return shipments[index];
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments [index] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && trackingCode == shipments[i].TrackingCode)
                        return shipments[i];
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
        public bool RemoveShipmnet(string trackingCode) 
        {
            //foreach (Shipment shipment in shipments)
            //{
            //    if (shipment.TrackingCode == trackingCode)
            //    {
            //       //shipment = null; cannot be assingned
            //    }
            //}
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode== trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            foreach (Shipment shipment in shipments) //look for the object and execute its fun 
            {
                if (shipment!=null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("=======================");
                }
               
            }
        }

        public void CalculateInsurance()
        {
            foreach (IInsurable shipment in shipments) //look for the object and execute its fun 
            {
                if (shipment != null)
                {
                    Console.Write($"{shipment.GetType().Name} Insurance : ");
                    Console.WriteLine(shipment.CalculateInsurance());
                    Console.WriteLine("=======================");
                }

            }
        }
        public void PrintTrackingStatuses()
        {
            foreach (ITrackable shipment in shipments) //look for the object and execute its fun 
            {
                if (shipment != null)
                {
                    Console.WriteLine(shipment.GetTrackingStatus());
                    Console.WriteLine("=======================");
                }

            }
        }
    }
        
    
}
