using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop01
{
    internal class ExpressShipment :Shipment
    {
        public decimal extraFee;
        public decimal ExtraFee 
        {
            get 
            {
                return extraFee;
            }
            set
            {
                if (value>0)
                {
                    extraFee = value;
                }
            }
        }
        public override float EstimatedCost
        {
            get { return base.EstimatedCost + (float)extraFee; }
        }

        public ExpressShipment(decimal extraFee, string trackingCode, string description, float weight, float deliveryfee, DeliveryAddress destination)
                                : base(trackingCode, description, weight, deliveryfee, destination)
                                        { extraFee = extraFee; }
            


        
    }
}
