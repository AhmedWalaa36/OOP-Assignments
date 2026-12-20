using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry;
        private decimal _customsFee;
        public InternationalShipment(string destinationCountry, decimal customsFee, string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                                : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value > 0)
                    _customsFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return (_deliveryFee + (_weight * 5)) + _customsFee;
            }
        }
        public string GetTrackingStatus()
        {

            return ($"Shipment {TrackingCode} is {Status}");

        }
        public decimal CalculateInsurance()
        {
            return 12 * EstimatedCost / 100;
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Report Generated");
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {_trackingCode}");
            Console.WriteLine($"Description: {_description}");
            Console.WriteLine($"Weight: {_weight}");
            Console.WriteLine($"Delivery Fee: {_deliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Customs Fees: {CustomsFee}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
        }
        //public override Shipment CopyShipment()
        //{
        //    InternationalShipment copy = new InternationalShipment(DestinationCountry, CustomsFee, TrackingCode, Description, Weight, DeliveryFee, Destination);
        //    return copy;
        //}


    }
}
