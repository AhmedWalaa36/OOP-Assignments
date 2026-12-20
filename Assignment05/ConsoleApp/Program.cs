using System.Diagnostics;
using System.Numerics;
using System.Xml.Schema;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Main - Assignment 05

            #region Part 01 - Theoretical Questions

            #region Q1 - Object Copying

            // Q1.a
            // What happens when you assign one object variable to another object variable?
            //the reference is copied so both variables point to the same object in memory

            // Q1.b
            // Does assigning one object to another create a new object? Explain.
            // no its make the new object points at the first object
            // Q1.c
            // What is the difference between copying an object and copying its reference?
            // copy object its take the values only and if we change any value it not affected in the other object
            // copying ref its make the second object points at the first object and if we change any value it affected in the other object
            #endregion

            #region Q2 - Shallow Copy vs Deep Copy

            // Q2.a
            // What is a Shallow Copy?
            //its allow us to make a new object
            //copy values of all value type fields , copy ref of all ref type fields

            // Q2.b
            // What is a Deep Copy?
            // create new object but each object has its own variables

            // Q2.c
            // What happens to reference-type members when a Shallow Copy is created?
            // its copy the ref

            // Q2.d
            // What happens to reference-type members when a Deep Copy is created?
            // its create new ref types members 

            // Q2.e
            // Give one situation where Deep Copy would be safer than Shallow Copy.
            // i dont know
            #endregion

            #region Q3 - Static Members

            // Q3.a
            // What is a static field, and how is it different from an instance field?
            // this static field its for all objects that created from a class
            // instance field each object has its own

            // Q3.b
            // What is a static method? Can a static method directly access instance members?
            //is a method for a class not related t any object , no its access only static members

            // Q3.c
            // What is a static constructor, and when is it executed?
            // A static constructor initializes static members,its excuted one time before we use the class

            // Q3.d
            // What is a static class? Can you create an object from a static class?
            // class we cant create object from it and we cant inherit from it and all members are static, no we cant create object
            #endregion

            #region Q4 - Extension Methods

            // Q4.a
            // What is an Extension Method?
            // add new methods to an existing type without modify its original code

            // Q4.b
            // What keyword must be used in the first parameter of an extension method?
            // this

            // Q4.c
            // Where must an extension method be declared?
            //in static class

            // Q4.d
            // Can an extension method access private members of the class it extends?
            // no
            #endregion

            #region Q5 - Partial Classes and Partial Methods

            // Q5.a
            // What is a Partial Class?
            //  partial class allows us to split one class into multiple files

            // Q5.b
            // Why would a developer split one class into multiple files?
            // organize the code , make large classes easier to maintain

            // Q5.c
            // What is a Partial Method?
            // partial method is a method declared in one part of a partial class and implemented in another part of the same class

            // Q5.d
            // What happens if a declared partial method has no implementation?
            // its declaration and calls are removed by the compiler, and no error occurs
            #endregion

            #endregion

            #region Object Copying

            //DeliveryAddress deliveryAddress = new DeliveryAddress("city", "street", 1);
            //Shipment shipment = new StandardShipment("ts1", "lap", 50, 500, deliveryAddress);
            //Shipment shipment1 = shipment;
            //Shipment shipment2 = shipment.CopyShipment();
            //Console.WriteLine(ReferenceEquals(shipment, shipment1)); //same object
            //Console.WriteLine(ReferenceEquals(shipment, shipment2)); // not the same object but same data

            #endregion

            #region Shallow Copy
            //DeliveryAddress deliveryAddress = new DeliveryAddress("city", "street", 1);
            //Shipment shipment = new StandardShipment("ts1", "lap", 50, 500, deliveryAddress);
            //Shipment shipment1 = shipment.ShallowCopy();
            //Console.WriteLine(ReferenceEquals(shipment1, shipment)); //not the same
            //shipment1.Destination.City = "cairo"; //same delivery address (i convert the struct DeliveryAddress to class)
            //shipment.PrintShipment();
            //shipment1.PrintShipment();

            #endregion

            #region Deep Copy
            //DeliveryAddress deliveryAddress = new DeliveryAddress("city", "street", 1);
            //Shipment shipment = new StandardShipment("ts1", "lap", 50, 500, deliveryAddress);
            //Shipment shipment1 = shipment.DeepCopy();
            //Console.WriteLine(ReferenceEquals(shipment1, shipment)); //not the same
            //shipment1.Destination.City = "cairo"; //not the same delivery address (i convert the struct DeliveryAddress to class)
            //shipment.PrintShipment();
            //shipment1.PrintShipment();
            #endregion

            #region Static Field 
            //DeliveryAddress deliveryAddress = new DeliveryAddress("city", "street", 1);
            //Shipment shipment = new StandardShipment("ts1", "lap", 50, 500, deliveryAddress);
            //Shipment shipment1 = new StandardShipment("ts2", "mic", 50, 500, deliveryAddress);
            //Console.WriteLine(Shipment.TotalShipmentsCreated);
            #endregion

            #region Static Constructor
            //DeliveryAddress deliveryAddress = new DeliveryAddress("city", "street", 1);
            //Shipment shipment = new StandardShipment("ts1", "lap", 50, 500, deliveryAddress);
            //Shipment shipment1 = new StandardShipment("ts2", "mic", 50, 500, deliveryAddress);
            //Shipment shipment2 = new StandardShipment("ts2", "mic", 50, 500, deliveryAddress);
            //Console.WriteLine(Shipment.TotalShipmentsCreated);

            #endregion

            #region  Static Method

            //Console.WriteLine(Shipment.GetTotalShipmentsCreated());

            #endregion

            #region Static Class
            //DeliveryUtilities.PrintSeparator();
            //DeliveryUtilities.PrintSystemTitle();
            //DeliveryUtilities.PrintSeparator();
            #endregion

            #region  Extension Methods
            //DeliveryAddress deliveryAddress = new DeliveryAddress("city", "street", 1);
            //Shipment shipment = new StandardShipment("ts1", "lap", 50, 500, deliveryAddress);
            //shipment.Status = "In Transit";
            //Console.WriteLine(shipment.GetSummary());
            //if (shipment.IsDelivered())
            //{
            //    Console.WriteLine("Shipment is Delivered");
            //}


            #endregion

            #region  Partial Shipment Class
            //DeliveryAddress deliveryAddress = new DeliveryAddress("city", "street", 1);
            //Shipment shipment = new StandardShipment("ts1", "lap", 50, 500, deliveryAddress);
            //shipment.Status = "in transit";
            //Console.WriteLine(shipment.GetTrackingStatus());
            //shipment.UpdateTrackingStatus("Deliverd");
            //Console.WriteLine(shipment.GetTrackingStatus());
            #endregion

            #region Partial Method
            //DeliveryAddress deliveryAddress = new DeliveryAddress("city", "street", 1);
            //Shipment shipment = new StandardShipment("ts1", "lap", 50, 500, deliveryAddress);
            //shipment.UpdateTrackingStatus("out of Delivery");
            #endregion

            #endregion
        }
    }
}
