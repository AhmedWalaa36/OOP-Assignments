using System.Runtime.InteropServices;

namespace oop01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part1 

            #region Q1
            //(a)
            //Class ---> ref type , siutable for complex data , cpies the ref , stored in heap , support inheritance
            //Stack ---> value type , siutable for simple data , copies the value , stored in stack , dosent support inheritance
            //(b)
            //because class support inheritance and this allow code reusability and easy to maintenance
            #endregion

            #region Q2
            //(a) ---> shipment is the parent
            //(b) ---> Expressshipment is the child 
            //(c) ---> trackingCode
            //(d) ---> because its easy to maintenance and redability

            #endregion

            #endregion

            #region part2

            Shipment[] shipments = new Shipment[3];
            DeliveryCenter center = new DeliveryCenter();
            Console.Write("please enter center name: ");
            center.CenterName = Console.ReadLine();

           

            string trackingCode;
            string description;
            float weight;
            float deliveryFee;
            string city;
            string street;
            int buildingNumber;

            for (int i = 0; i < shipments.Length; i++)
            {
                Console.WriteLine($"please enter info of shipment {i + 1}");
                Console.WriteLine("==============================================");

                Console.Write("please enter tracking code: ");
                trackingCode = Console.ReadLine();

                Console.Write("please enter weight: ");
                weight = float.Parse(Console.ReadLine());

                Console.Write("please enter delivery fees: ");
                deliveryFee = float.Parse(Console.ReadLine());

                Console.Write("please enter description: ");
                description = Console.ReadLine();

                Console.Write("please enter Delivery Address city: ");
                city = Console.ReadLine();

                Console.Write("please enter Delivery Address street: ");
                street = Console.ReadLine();

                Console.Write("please enter Delivery Address building number: ");
                buildingNumber = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);


                //shipments[i] = new Shipment(trackingCode, description, weight, deliveryFee, address);

                if (i==0)
                {
                    shipments[0] = new StandardShipment(trackingCode,description,weight,deliveryFee,address);
                    if (center.AddShipment(shipments[i]))
                    {
                        Console.WriteLine("Shipment Added Successfully");
                    }
                    else
                    {
                        Console.WriteLine("Delivery Center is Full");
                    }
                }
               

                if (i==1)
                {
                    
                    Console.Write("please enter extra fees");
                    decimal extraFee = decimal.Parse(Console.ReadLine());
                    shipments[1] = new ExpressShipment(extraFee, trackingCode, description, weight, deliveryFee, address);
                    if (center.AddShipment(shipments[i]))
                    {
                        Console.WriteLine("Shipment Added Successfully");
                    }
                    else
                    {
                        Console.WriteLine("Delivery Center is Full");
                    }
                }

                if (i == 2)
                {
                    Console.Write("please enter destination country : ");
                    string destinationCountry = Console.ReadLine();
                    Console.Write("please enter custom fees : ");
                     decimal customsFee = decimal.Parse(Console.ReadLine());
                    shipments[2] = new InternationalShipment(destinationCountry, customsFee, trackingCode, description, weight, deliveryFee, address);
                    if (center.AddShipment(shipments[i]))
                    {
                        Console.WriteLine("Shipment Added Successfully");
                    }
                    else
                    {
                        Console.WriteLine("Delivery Center is Full");
                    }
                }
               
            }
            Console.WriteLine("Print all Shipments ");
            Console.WriteLine("==============================================");

            for (int i = 0; i < shipments.Length; i++)
            {
                shipments[i] = center[i];
                Console.WriteLine($"shipment {i + 1}");
                shipments[i].PrintShipment();
            }
            Console.WriteLine("==============================================");

            Console.WriteLine("please enter tracking code to remove the shipment : ");

            trackingCode = Console.ReadLine();
            Shipment shipment = center[trackingCode];

            if (shipment != null)
            {
                center.RemoveShipment(trackingCode);
                Console.WriteLine("Shipment deleted successfuly.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.WriteLine("==============================================");

            Console.WriteLine("Print remaining Shipments ");
            Console.WriteLine("==============================================");

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i]!=null)
                {
                    shipments[i] = center[i];
                    Console.WriteLine($"shipment {i + 1}");
                    shipments[i].PrintShipment();
                }
               
            }
            Console.WriteLine("==============================================");


            #endregion


        }
    }
}
