using System;
using oop01;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01

            #region Q1
            //a) Abstraction ---> is hiding implementation details and showing only essential features.
            //b) It helps us manage complexity by hiding unnecessary implementation details.
            #endregion

            #region Q2
            //a) Interface defines a contract that classes must implement.
            //   Abstract class can contain fields, constructors, properties,
            //   and implemented or abstract methods.

            //b) When different or unrelated classes need to follow the same contract.

            //c) A class cannot inherit from multiple classes,
            //   but it can implement multiple interfaces.
            #endregion

            #endregion

            #region Part 02

            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Street 1", 10);
            DeliveryAddress address2 = new DeliveryAddress("Giza", "Street 2", 20);
            DeliveryAddress address3 = new DeliveryAddress("Cairo", "Street 3", 30);

            StandardShipment standardShipment =
                new StandardShipment("SH001", "Laptop", 5, 50, address1);

            ExpressShipment expressShipment =
                new ExpressShipment(30, "SH002", "Mobile", 5, 50, address2);

            InternationalShipment internationalShipment =
                new InternationalShipment("Germany", 100, "SH003", "Clothes", 10, 70, address3);

            DeliveryCenter center = new DeliveryCenter();
            center.CenterName = "Cairo Center";

            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            center.PrintAllShipments();

            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            center.PrintTrackingStatuses();

            DeliveryReport report = new DeliveryReport();

            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");

            report.PrintInsurance(standardShipment);
            report.PrintInsurance(expressShipment);
            report.PrintInsurance(internationalShipment);

            Console.WriteLine("==========================================");

            ITrackable[] trackableShipments =
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            IInsurable[] insurableShipments =
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine($"Insurance : {shipment.CalculateInsurance():0.00} EGP");
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            #endregion
        }
    }
}