using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop01
{
    internal class InternationalShipment :Shipment
    {

        private string destinationCountry;
        private decimal customsFee;


        public InternationalShipment(string destinationCountry, decimal customsFee, string trackingCode, string description, float weight, float deliveryfee, DeliveryAddress destination)
            :  base(trackingCode, description, weight, deliveryfee, destination)
        {
            
            DestinationCountry = destinationCountry;
            CustomFee = customsFee;
        }

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set {
                if (string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
               
            }
        }
        public decimal CustomFee 
        {
            get { return customsFee; }

            set
            {
                if (value > 0)
                {
                    customsFee = value;
                }
            }
        }
        public override float EstimatedCost
        {
            get { return base.EstimatedCost + (float)customsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("=============== International Shipment =================");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"weight : {Weight}");
            Console.WriteLine($"deliveryfee : {Deliveryfee}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost}");
            Console.WriteLine($"Custom Fee : {CustomFee}");
            Console.WriteLine($"destination : {Destination.GetFullAddress()}");
            Console.WriteLine("================================");

        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Generating Customs Report...");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomFee}");
        }
    }
}
